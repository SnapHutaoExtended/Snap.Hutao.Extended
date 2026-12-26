// Licensed under the MIT license.

using Microsoft.Data.Sqlite;
using System.IO;
using System.Security.Cryptography;

namespace Snap.Hutao.Remastered.Core.Database;

internal sealed record DatabaseOpenResult(string Folder, string? Backup, int Upgrades, bool Created, bool Relocated);

/// <summary>Owns the decision to create, reuse, or upgrade the current user's database.</summary>
internal sealed class UserDatabaseStore(string local, string home)
{
    internal const string SelectionFile = "Snap.Hutao.Extended.active";
    private const string SelectionHeader = "Snap.Hutao.Extended/1";
    internal const string BackupFolder = "Snap.Hutao.Extended.Backups";
    internal const string LibraryFolder = "Snap.Hutao.Extended.Libraries";

    public string Home { get; } = Normalize(home);

    public static string Normalize(string path)
    {
        if (!Path.IsPathFullyQualified(path) || (OperatingSystem.IsWindows() && (!char.IsAsciiLetter(path[0]) || path[1] != ':')) || path.Contains('\n') || path.Contains('\r'))
        {
            throw new IOException("A local drive and an absolute database path are required.");
        }

        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
    }

    public static bool Same(string a, string b) => string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);

    public bool PackageOwned(string folder)
    {
        string root = Path.Combine(Normalize(local), "Packages") + Path.DirectorySeparatorChar;
        return (Normalize(folder) + Path.DirectorySeparatorChar).StartsWith(root, StringComparison.OrdinalIgnoreCase);
    }

    // File.Exists returns false on access errors. Such a failure must never mean
    // "fresh installation" and must not be followed by a ReadWriteCreate open.
    public static bool Exists(string path)
    {
        try
        {
            return (File.GetAttributes(path) & FileAttributes.Directory) == 0
                ? true
                : throw new IOException($"Expected a file at '{path}'.");
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return false;
        }
    }

    public static string Database(string folder) => Path.Combine(folder, DatabaseSchema.UserDatabaseFileName);

    public string? RememberedFolder()
    {
        string path = Path.Combine(Home, SelectionFile);
        if (!Exists(path))
        {
            return null;
        }

        string[] lines = File.ReadAllLines(path);
        return lines is [SelectionHeader, string saved] ? Normalize(saved)
            : throw new InvalidDataException($"Cannot read the saved database location in '{path}'.");
    }

    public void Remember(string folder)
    {
        folder = Normalize(folder);
        if (PackageOwned(folder) || !Exists(Database(folder)))
        {
            throw new IOException($"A persistent database is required in '{folder}'.");
        }

        if (RememberedFolder() is { } saved && Same(saved, folder))
        {
            return;
        }

        Directory.CreateDirectory(Home);
        string path = Path.Combine(Home, SelectionFile);
        string staging = path + "." + Guid.NewGuid().ToString("N");
        try
        {
            using (FileStream stream = File.Open(staging, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                using StreamWriter writer = new(stream, leaveOpen: true);
                writer.WriteLine(SelectionHeader);
                writer.WriteLine(folder);
                writer.Flush();
                stream.Flush(flushToDisk: true);
            }

            File.Move(staging, path, overwrite: true);
        }
        finally
        {
            File.Delete(staging);
        }
    }

    // Always resolve before EF is constructed. Only a truly empty installation
    // can reach CreateFresh. A missing previous choice is a recovery condition.
    public DatabaseOpenResult? Resolve(string? configured, string? previous, string? requested,
        string? approved, string? appPackage, Func<IReadOnlyList<LegacyDataSource>, string?> choose)
    {
        string? remembered = RememberedFolder();
        bool explicitSwitch = !string.IsNullOrWhiteSpace(requested);
        bool missingSelection = !explicitSwitch &&
            ((remembered is not null && !Exists(Database(remembered))) ||
             (!string.IsNullOrWhiteSpace(approved) && !Exists(Database(Normalize(approved)))));
        if (!explicitSwitch && !missingSelection && !string.IsNullOrWhiteSpace(approved) && remembered is not null && Same(approved, remembered))
        {
            return Open(approved, previouslySelected: true);
        }

        string? selected;
        if (explicitSwitch)
        {
            selected = Normalize(requested!);
        }
        else
        {
            List<LegacyDataSource> sources = LegacyDataSource.Find(local, Path.GetDirectoryName(Home)!, null,
                out string? incomplete, remembered, approved, configured, appPackage, previous);
            if (sources.Count == 0)
            {
                string? unavailable = remembered ?? (!string.IsNullOrWhiteSpace(approved) ? approved : incomplete);
                if (unavailable is not null)
                {
                    throw new IOException($"Cannot find the original Userdata.db. Check the previous location or restore the complete backup.\n{unavailable}");
                }

                return CreateFresh(Home);
            }

            string? last = remembered ?? approved;
            int index = string.IsNullOrWhiteSpace(last) ? -1 : sources.FindIndex(item => Same(item.Folder, last));
            if (index >= 0)
            {
                LegacyDataSource previousSelection = sources[index] with { WasSelected = true };
                sources.RemoveAt(index);
                sources.Insert(0, previousSelection);
            }

            // A disconnected previous drive must not silently switch the user to
            // a different account library, even when only one is still visible.
            selected = sources.Count == 1 && !missingSelection ? sources[0].Folder : choose(sources);
            if (selected is null)
            {
                return null;
            }

            if (!sources.Any(source => Same(source.Folder, selected)))
            {
                throw new InvalidDataException("The selected database is not in the list.");
            }
        }

        // An unselected Extended LocalState database would otherwise disappear
        // when this package is uninstalled. Leave the file itself untouched.
        if (string.IsNullOrWhiteSpace(approved) && appPackage is not null && PackageOwned(appPackage) && !Same(appPackage, selected) && Exists(Database(appPackage)))
        {
            Backup(appPackage);
        }

        return Open(selected);
    }

    public DatabaseOpenResult CreateFresh(string folder)
    {
        folder = Normalize(folder);
        if (PackageOwned(folder) || Occupied(folder) || RememberedFolder() is not null)
        {
            throw new IOException($"An existing data location must be resolved before creating a database in '{folder}'.");
        }

        Directory.CreateDirectory(folder);
        string stage = Path.Combine(folder, $"Userdata.new-{Guid.NewGuid():N}.db");
        try
        {
            using (File.Open(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
            }

            DatabaseSchema.Upgrade(new SqliteConnectionStringBuilder
            {
                DataSource = stage,
                Mode = SqliteOpenMode.ReadWrite,
                Pooling = false,
            }.ToString());
            if (!DatabaseSchema.IsCurrent(stage, verifyIntegrity: true) || Occupied(folder))
            {
                throw new InvalidDataException("The new database could not be published safely.");
            }

            File.Move(stage, Database(folder));
            return new(folder, null, 0, true, false);
        }
        finally
        {
            File.Delete(stage);
        }
    }

    public DatabaseOpenResult Open(string folder, bool previouslySelected = false)
    {
        folder = Normalize(folder);
        string source = Database(folder);
        if (!Exists(source))
        {
            throw new FileNotFoundException("The selected database is missing. No new database was created.", source);
        }

        bool relocate = PackageOwned(folder);
        if (previouslySelected && !relocate && DatabaseSchema.IsCurrent(source, verifyIntegrity: false))
        {
            RequireWritable(source);
            return new(folder, null, 0, false, false);
        }

        // Preserve the complete original first. Probe only the working copy.
        // No file from a removable package directory becomes the active store.
        string backup = Backup(folder);
        string target = relocate ? AvailableFolder() : folder;
        Directory.CreateDirectory(target);
        string work = Path.Combine(target, $"Userdata.check-{Guid.NewGuid():N}.db");
        try
        {
            foreach (string suffix in new[] { "", "-wal", "-journal" })
            {
                if (Exists(Database(backup) + suffix))
                {
                    File.Copy(Database(backup) + suffix, work + suffix);
                }
            }

            DatabaseSchema.ConsolidateSnapshot(work);
            int upgrades = 0;
            if (!DatabaseSchema.IsCurrent(work, verifyIntegrity: false))
            {
                upgrades = DatabaseSchema.UpgradeExisting(work);
                if (!DatabaseSchema.IsCurrent(work, verifyIntegrity: true))
                {
                    throw new InvalidDataException("The upgraded copy is not compatible with this client.");
                }
            }

            VerifyUnchanged(folder, backup);
            if (relocate)
            {
                if (Occupied(target) || DatabaseSchema.HasJournalFiles(work))
                {
                    throw new IOException("The destination is no longer empty or the snapshot has an active journal.");
                }

                File.Move(work, Database(target));
            }
            else
            {
                RequireWritable(source);
                if (upgrades != 0)
                {
                    // Same verified scripts, now under an IMMEDIATE transaction on
                    // the original. Do not replace its file identity or ACLs.
                    DatabaseSchema.UpgradeExisting(source);
                }

                if (!DatabaseSchema.IsCurrent(source, verifyIntegrity: false))
                {
                    throw new InvalidDataException("The current file no longer matches the checked snapshot.");
                }
            }

            return new(target, backup, upgrades, false, relocate);
        }
        catch (Exception exception) when (exception is SqliteException or InvalidDataException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidDataException($"{exception.Message}\nBackup: {backup}", exception);
        }
        finally
        {
            foreach (string suffix in new[] { "", "-wal", "-shm", "-journal" })
            {
                File.Delete(work + suffix);
            }
        }
    }

    public string Backup(string folder)
    {
        string source = Database(folder);
        string directory = Path.Combine(Home, BackupFolder, $"{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);

        // FileShare.Read rejects another process writing the source. Keep the
        // database locked for the entire copy, including WAL and rollback logs.
        using FileStream main = File.Open(source, FileMode.Open, FileAccess.Read, FileShare.Read);
        CopyChecked(main, Database(directory));
        foreach (string suffix in new[] { "-wal", "-shm", "-journal" })
        {
            string path = source + suffix;
            if (Exists(path))
            {
                using FileStream sidecar = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                CopyChecked(sidecar, Database(directory) + suffix);
            }
        }

        // Earlier packages could hold additional before-import snapshots and
        // pending imports. Keep these intact outside the uninstall boundary.
        if (PackageOwned(folder))
        {
            foreach (string file in Directory.EnumerateFiles(folder, "Userdata.*.db*"))
            {
                string name = Path.GetFileName(file);
                if (name.StartsWith("Userdata.check-", StringComparison.OrdinalIgnoreCase) || (File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0)
                {
                    continue;
                }

                using FileStream other = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read);
                CopyChecked(other, Path.Combine(directory, name));
            }
        }

        File.WriteAllText(Path.Combine(directory, "source.txt"), source);
        return directory;
    }

    private static void CopyChecked(FileStream input, string destination)
    {
        using FileStream output = new(destination, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
        input.CopyTo(output);
        output.Flush(flushToDisk: true);
        output.Position = 0;
        input.Position = 0;
        if (input.Length != output.Length || !SHA256.HashData(input).AsSpan().SequenceEqual(SHA256.HashData(output)))
        {
            throw new IOException("The database backup did not pass its integrity check.");
        }
    }

    private static void VerifyUnchanged(string folder, string backup)
    {
        foreach (string suffix in new[] { "", "-wal", "-journal" })
        {
            string path = Database(folder) + suffix;
            string copy = Database(backup) + suffix;
            if (!Exists(path) && !Exists(copy))
            {
                continue;
            }

            using FileStream input = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            using FileStream check = File.OpenRead(copy);
            if (input.Length != check.Length || !SHA256.HashData(input).AsSpan().SequenceEqual(SHA256.HashData(check)))
            {
                throw new IOException("The database changed while it was being checked. Close other clients and retry.");
            }
        }
    }

    private static void RequireWritable(string source)
    {
        using FileStream file = File.Open(source, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete);
    }

    internal static bool Occupied(string folder)
    {
        string path = Database(folder);
        return Exists(path) || Exists(path + "-wal") || Exists(path + "-shm") || Exists(path + "-journal")
            || Exists(Path.Combine(folder, DatabaseSchema.PendingUserDatabaseFileName));
    }

    internal static bool HasRecoveryFiles(string folder)
    {
        if (Occupied(folder))
        {
            return true;
        }

        // An interrupted import, older snapshot or a remaining backup is a
        // recovery clue, never evidence that the user had no database.
        if (!Directory.Exists(folder))
        {
            return false;
        }

        string backups = Path.Combine(folder, BackupFolder);
        return Directory.EnumerateFiles(folder, "Userdata.*.db*").Any()
            || (Directory.Exists(backups) && Directory.EnumerateDirectories(backups).Any());
    }

    private string AvailableFolder()
    {
        return Occupied(Home)
            ? Path.Combine(Home, LibraryFolder, $"{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}")
            : Home;
    }
}
