// Licensed under the MIT license.

using System.IO;
using System.Text.Json;

namespace Snap.Hutao.Remastered.Core.Database;

internal sealed record LegacyDataSource(string Edition, string Folder)
{
    public bool WasSelected { get; init; }

    public string Description
    {
        get
        {
            FileInfo info = new(UserDatabaseStore.Database(Folder));
            return $"{Edition} · {info.Length:N0} B · {info.LastWriteTime:yyyy-MM-dd HH:mm:ss}\n{info.FullName}";
        }
    }

    public static List<LegacyDataSource> Find(string local, string documents, string? destination, params string?[] additional)
    {
        return Find(local, documents, destination, out _, additional);
    }

    public static List<LegacyDataSource> Find(string local, string documents, string? destination, out string? incomplete, params string?[] additional)
    {
        string? recovery = null;
        List<LegacyDataSource> sources = [];
        HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrEmpty(destination))
        {
            seen.Add(UserDatabaseStore.Normalize(destination));
        }

        AddUnpackaged("Snap.Hutao.Extended", "Snap.Hutao.Extended");
        AddUnpackaged("Snap.Furina", "Snap.Furina.Client");
        AddUnpackaged("Snap.Furina", "Snap.Furina");
        AddUnpackaged("Snap.Hutao.Remastered", "SnapHutaoRemastered");
        AddUnpackaged("Snap.Hutao.Remastered", "Snap.Hutao.Remastered");
        AddUnpackaged("Snap.Hutao", "Snap.Hutao");
        AddUnpackaged("Snap.Hutao", "SnapHutao");
        if (Path.IsPathFullyQualified(documents))
        {
            string home = Path.Combine(documents, "Hutao");
            Add("Snap.Hutao", home);
            string libraries = Path.Combine(home, UserDatabaseStore.LibraryFolder);
            if (Directory.Exists(libraries))
            {
                foreach (string path in Directory.EnumerateDirectories(libraries))
                {
                    Add("Snap.Hutao.Extended", path);
                }
            }
        }

        // Only check the known package families and the current user's data folders.
        string packages = Path.Combine(local, "Packages");
        if (Directory.Exists(packages))
        {
            EnumerationOptions options = new() { IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };
            foreach (string directory in Directory.EnumerateDirectories(packages, "*", options))
            {
                string name = Path.GetFileName(directory);
                string? edition = name.Split('_', 2)[0].ToUpperInvariant() switch
                {
                    "SNAP.HUTAO.EXTENDED" => "Snap.Hutao.Extended",
                    "SNAP.FURINA.CLIENT" => "Snap.Furina",
                    "60568DGPSTUDIO.SNAPHUTAO" => "Snap.Hutao",
                    "E8B6E2B3-D2A0-4435-A81D-2A16AAF405C8" or "SNAP.HUTAO.REMASTERED" => "Snap.Hutao.Remastered",
                    _ => null,
                };
                if (edition is not null)
                {
                    Add(edition, Path.Combine(directory, "LocalState", "Hutao"));
                }
            }
        }

        // Identify the originating edition by its known path first. Reusing
        // that path in Extended must not change the label of the source.
        foreach (string? path in additional)
        {
            if (!string.IsNullOrWhiteSpace(path))
            {
                Add("Snap.Hutao.Extended", path);
            }
        }

        incomplete = recovery;
        return sources;

        void AddUnpackaged(string edition, string name)
        {
            string folder = Path.Combine(local, name);
            Add(edition, folder);
            string settings = Path.Combine(folder, "settings.json");
            if (!File.Exists(settings))
            {
                return;
            }

            string? resolved = null;
            try
            {
                using FileStream file = File.OpenRead(settings);
                using JsonDocument document = JsonDocument.Parse(file);
                if (document.RootElement.ValueKind == JsonValueKind.Object
                    && document.RootElement.TryGetProperty("Snap::Hutao::Application::DataFolderPath", out JsonElement value)
                    && value.ValueKind == JsonValueKind.String
                    && value.GetString() is { Length: > 0 } configured
                    && Path.IsPathFullyQualified(configured)
                    && char.IsAsciiLetter(configured[0]) && configured[1] == ':')
                {
                    resolved = configured;
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
            {
                // A damaged settings file must not block discovery of other sources.
            }

            if (resolved is not null)
            {
                // Access errors for an actual database must not be mistaken for
                // a broken configuration file or a fresh installation.
                Add(edition, resolved);
            }
        }

        void Add(string edition, string directory)
        {
            string path = UserDatabaseStore.Normalize(directory);
            if (!seen.Add(path))
            {
                return;
            }

            if (UserDatabaseStore.Exists(UserDatabaseStore.Database(path)))
            {
                sources.Add(new(edition, path));
            }
            else if (recovery is null && UserDatabaseStore.HasRecoveryFiles(path))
            {
                recovery = path;
            }
        }
    }
}
