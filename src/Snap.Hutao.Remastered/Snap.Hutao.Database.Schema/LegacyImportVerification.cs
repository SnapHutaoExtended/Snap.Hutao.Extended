// Licensed under the MIT license.

using Microsoft.Data.Sqlite;
using Snap.Hutao.Remastered.Core.Database;
using System.Text.Json;

namespace Snap.Hutao.Remastered.Service;

internal static class LegacyImportVerification
{
    public static void Run(string root)
    {
        string local = Path.Combine(root, "Local");
        string documents = Path.Combine(root, "Documents");
        string destination = Path.Combine(local, "Extended");
        string source = Path.Combine(local, "Packages", "Snap.Furina.Client_test", "LocalState", "Hutao");
        string original = Path.Combine(documents, "Hutao");
        string remastered = Path.Combine(local, "Packages", "E8B6E2B3-D2A0-4435-A81D-2A16AAF405C8_test", "LocalState", "Hutao");
        string custom = Path.Combine(root, "Custom folder");
        string settings = Path.Combine(local, "SnapHutaoRemastered");
        Directory.CreateDirectory(settings);
        File.WriteAllText(Path.Combine(settings, "settings.json"), JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["Snap::Hutao::Application::DataFolderPath"] = custom,
        }));

        foreach (string folder in new[] { destination, source, original, remastered, custom, Path.Combine(local, "Packages", "Unrelated_test", "LocalState", "Hutao") })
        {
            Directory.CreateDirectory(folder);
            File.WriteAllBytes(Db(folder), []);
        }

        List<LegacyDataSource> found = LegacyDataSource.Find(local, documents, destination);
        Require(found.Contains(new("Snap.Furina", source)) && found.Contains(new("Snap.Hutao", original))
            && found.Contains(new("Snap.Hutao.Remastered", remastered)), "Legacy package discovery failed");
        Require(found.Count == (OperatingSystem.IsWindows() ? 4 : 3), "Unexpected discovery results");
        Require(!LegacyDataSource.Find(local, documents, original).Any(item => item.Folder == original), "Destination offered as a source");
        File.WriteAllText(Path.Combine(settings, "settings.json"), "{");
        Require(LegacyDataSource.Find(local, documents, destination).Count == 3, "Malformed settings blocked discovery");

        UserDatabaseStore store = new(local, original);
        DatabaseSchema.Upgrade(ConnectionString(source), "20251001045335_GameAccountAddMacAddressAndMid");
        DatabaseSchema.Upgrade(ConnectionString(destination));
        byte[] current = File.ReadAllBytes(Db(destination));
        string pending = Path.Combine(destination, DatabaseSchema.PendingUserDatabaseFileName);
        File.WriteAllText(pending, "prior pending import");
        byte[] originalBytes;
        byte[] wal;
        using (SqliteConnection writer = new(ConnectionString(source)))
        {
            writer.Open();
            using SqliteCommand write = writer.CreateCommand();
            write.CommandText = """
                PRAGMA journal_mode = WAL;
                PRAGMA wal_autocheckpoint = 0;
                INSERT INTO settings VALUES ('Snap::Hutao::GachaLog::Test', 'retained');
                INSERT INTO settings VALUES ('Snap::Hutao::Account::Test', 'retained');
                INSERT INTO users (InnerId, IsSelected) VALUES ('u', 1);
                INSERT INTO daily_notes (InnerId, DailyTaskNotify, DailyTaskNotifySuppressed, ExpeditionNotify,
                    ExpeditionNotifySuppressed, HomeCoinNotifySuppressed, HomeCoinNotifyThreshold, ResinNotifySuppressed,
                    ResinNotifyThreshold, TransformerNotify, TransformerNotifySuppressed, Uid, UserId)
                    VALUES ('n', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '123456789', 'u');
                INSERT INTO game_accounts (InnerId, "Index", MihoyoSDK, Name, Type) VALUES ('a', 1, 'fixture', 'test', 0);
                INSERT INTO object_cache ("Key", ExpireTime) VALUES ('test', '2040-01-01');
                INSERT INTO gacha_archives (InnerId, IsSelected, Uid) VALUES ('g', 1, '123456789');
                """;
            write.ExecuteNonQuery();
            originalBytes = ReadOpenFile(Db(source));
            wal = ReadOpenFile(Db(source) + "-wal");
        }

        File.WriteAllBytes(Db(source), originalBytes);
        File.WriteAllBytes(Db(source) + "-wal", wal);
        File.WriteAllText(Path.Combine(source, "Userdata.before-import-prior.db"), "older backup");
        Require(store.Resolve(null, null, null, null, null, choices =>
        {
            Require(choices.Count >= 3 && choices.All(option => option.Description.Contains(Db(option.Folder))), "Missing choice details");
            return null;
        }) is null, "Cancelling selected a database");
        Require(!Directory.Exists(Path.Combine(original, "Snap.Hutao.Extended.Backups")), "Cancelling should not create files");
        DatabaseOpenResult selected = store.Resolve(destination, null, null, null, null, _ => source)!;
        Require(selected.Relocated && selected.Upgrades == 10 && selected.Folder != original, "Package placement/upgrade");
        Require(File.Exists(Db(original)) && new FileInfo(Db(original)).Length == 0, "Existing destination replaced");
        Require(File.ReadAllBytes(Db(source)).SequenceEqual(originalBytes) && File.ReadAllBytes(Db(source) + "-wal").SequenceEqual(wal), "Source WAL was changed");
        Require(File.ReadAllBytes(Db(selected.Backup!)).SequenceEqual(originalBytes) && File.ReadAllBytes(Db(selected.Backup!) + "-wal").SequenceEqual(wal), "Original was not backed up");
        Require(File.ReadAllText(Path.Combine(selected.Backup!, "Userdata.before-import-prior.db")) == "older backup", "Existing backup lost");
        CheckContent(selected.Folder);
        store.Remember(selected.Folder);
        Require(store.RememberedFolder() == selected.Folder, "Persistence after uninstall");
        DatabaseOpenResult reused = store.Resolve(destination, null, null, selected.Folder, null, _ => throw new Exception("Prompted again"))!;
        Require(!reused.Created && !reused.Relocated && reused.Backup is null && reused.Upgrades == 0, "Unnecessary repeated takeover");
        CheckContent(reused.Folder);
        Require(current.SequenceEqual(File.ReadAllBytes(Db(destination))) && File.ReadAllText(pending) == "prior pending import", "Overwrote another database");
        DatabaseOpenResult keep = store.Open(destination);
        Require(!keep.Created && keep.Upgrades == 0 && !keep.Relocated && keep.Folder == destination, "Did not take over current file");
        Require(current.SequenceEqual(File.ReadAllBytes(Db(destination))) && current.SequenceEqual(File.ReadAllBytes(Db(keep.Backup!))), "Compatible file or backup changed");

        string durable = Path.Combine(root, "Existing");
        Directory.CreateDirectory(durable);
        File.WriteAllBytes(Db(durable), originalBytes);
        File.WriteAllBytes(Db(durable) + "-wal", wal);
        DatabaseOpenResult inPlace = store.Open(durable);
        Require(inPlace.Folder == durable && inPlace.Upgrades == 10 && !inPlace.Relocated, "Existing library copied away");
        Require(File.ReadAllBytes(Db(inPlace.Backup!)).SequenceEqual(originalBytes) && File.ReadAllBytes(Db(inPlace.Backup!) + "-wal").SequenceEqual(wal), "Incomplete upgrade backup");
        CheckContent(durable);
        Sql(durable, "DROP TABLE __EFMigrationsHistory;");
        byte[] withoutHistory = File.ReadAllBytes(Db(durable));
        Require(store.Open(durable).Upgrades == 0 && withoutHistory.SequenceEqual(File.ReadAllBytes(Db(durable))), "Compatible history-free file was rewritten");
        CheckContent(durable);

        string freshRoot = Path.Combine(root, "New");
        string freshLocal = Path.Combine(freshRoot, "Local");
        string freshHome = Path.Combine(freshRoot, "Documents", "Hutao");
        UserDatabaseStore empty = new(freshLocal, freshHome);
        Require(empty.Resolve(null, null, null, null, null, _ => throw new Exception())!.Created, "No first database");
        DatabaseOpenResult only = empty.Resolve(null, null, null, null, null, _ => throw new Exception())!;
        Require(!only.Created && only.Backup is not null && only.Folder == freshHome, "Single source was not adopted");
        empty.Remember(freshHome);
        File.Move(Db(freshHome), Db(freshHome) + ".saved");
        ExpectFailure(() => empty.Resolve(null, null, null, freshHome, null, _ => throw new Exception()));
        ExpectFailure(() => empty.CreateFresh(freshHome));
        Require(!File.Exists(Db(freshHome)), "Missing previous database was silently recreated");
        File.Move(Db(freshHome) + ".saved", Db(freshHome));
        using (File.Open(Db(freshHome), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            ExpectFailure(() => empty.Open(freshHome));
        }

        VerifyRecovery(root, current);
        VerifyRetiredFields(root);

        string invalid = Path.Combine(root, "Invalid");
        Directory.CreateDirectory(invalid);
        foreach (byte[] bytes in new[] { Array.Empty<byte>(), new byte[] { 1, 2, 3, 4 } })
        {
            File.WriteAllBytes(Db(invalid), bytes);
            ExpectFailure(() => store.Open(invalid));
            Require(bytes.SequenceEqual(File.ReadAllBytes(Db(invalid))), "Replaced unreadable input");
        }

        File.WriteAllBytes(Db(invalid), current);
        Sql(invalid, "INSERT INTO __EFMigrationsHistory VALUES ('29990101000000_Future','100');");
        byte[] future = File.ReadAllBytes(Db(invalid));
        ExpectFailure(() => store.Open(invalid));
        Require(future.SequenceEqual(File.ReadAllBytes(Db(invalid))), "Future database changed");
        File.WriteAllBytes(Db(invalid), current);
        Sql(invalid, "DROP TABLE users;");
        byte[] broken = File.ReadAllBytes(Db(invalid));
        ExpectFailure(() => store.Open(invalid));
        Require(broken.SequenceEqual(File.ReadAllBytes(Db(invalid))), "Incomplete database changed");
        Console.WriteLine("PASS: direct use, backup, WAL, durable packages, conflict handling, account retention, missing/locked/corrupt/future files and reinstall.");
    }

    private static void VerifyRecovery(string root, byte[] current)
    {
        string local = Path.Combine(root, "PackageOnly", "Local");
        string package = Path.Combine(local, "Packages", "Snap.Hutao.Extended_test", "LocalState", "Hutao");
        string home = Path.Combine(root, "PackageOnly", "Documents", "Hutao");
        Directory.CreateDirectory(package);
        UserDatabaseStore store = new(local, home);
        foreach (string suffix in new[] { "db-wal", "db-shm", "db-journal", "pending-import.db", "before-import-orphan.db" })
        {
            string remnant = Path.Combine(package, "Userdata." + suffix);
            File.WriteAllText(remnant, "retained");
            ExpectFailure(() => store.Resolve(null, null, null, null, null, _ => throw new Exception()));
            Require(!File.Exists(Db(home)) && File.ReadAllText(remnant) == "retained", "Orphaned database material replaced");
            File.Delete(remnant);
        }

        File.WriteAllBytes(Db(package), current);
        DatabaseOpenResult moved = store.Resolve(null, null, null, null, package, _ => throw new Exception())!;
        Require(moved.Relocated && moved.Folder == home && moved.Upgrades == 0 && !moved.Created, "Unexpected single package selection");
        Require(current.SequenceEqual(File.ReadAllBytes(Db(package))) && current.SequenceEqual(File.ReadAllBytes(Db(moved.Backup!))), "Damaged package source");
        store.Remember(home);
        Require(store.Resolve(null, null, null, null, package, choices =>
        {
            Require(choices.Count == 2 && choices[0].WasSelected && choices[0].Folder == home
                && choices[0].Edition == "Snap.Hutao" && !choices[1].WasSelected, "The prior choice changed the edition or was not identified");
            return null;
        }) is null, "Reinstall bypassed multiple database selection");
        File.Move(Db(home), Db(home) + ".offline");
        Require(store.Resolve(null, null, null, null, package, _ => null) is null, "Silently fell back to an unselected package");
        File.Move(Db(home) + ".offline", Db(home));
        File.Move(Db(package), Db(package) + ".removed");
        DatabaseOpenResult restored = store.Resolve(null, null, null, null, null, _ => throw new Exception())!;
        Require(restored.Folder == home && restored.Backup is not null && !restored.Created, "Reinstall did not reopen the durable database");
    }

    private static void VerifyRetiredFields(string root)
    {
        string folder = Directory.CreateDirectory(Path.Combine(root, "OldInventory")).FullName;
        DatabaseSchema.Upgrade(ConnectionString(folder), "20240616104646_UidProfilePicture");
        Sql(folder, """
            INSERT INTO game_accounts (InnerId, AttachUid, Type, Name, MihoyoSDK) VALUES ('a','123456789',0,'user','fixture');
            INSERT INTO cultivate_projects (InnerId, IsSelected, Name, AttachedUid) VALUES ('p', 1, 'project', '123456789');
            INSERT INTO avatar_infos (InnerId, Uid, Info) VALUES ('c', '123456789', 'old');
            INSERT INTO inventory_weapons (InnerId, ProjectId, ItemId, Level, PromoteLevel) VALUES ('w','p',1,25,1);
            INSERT INTO inventory_reliquaries (InnerId, ProjectId, ItemId, Level, MainPropId, AppendPropIdList) VALUES ('r','p',2,18,3,'old');
            """);
        UserDatabaseStore store = new(Path.Combine(root, "LegacyLocal"), Path.Combine(root, "LegacyDocuments", "Hutao"));
        DatabaseOpenResult upgraded = store.Open(folder);
        using SqliteConnection check = new(ConnectionString(folder));
        check.Open();
        using SqliteCommand read = check.CreateCommand();
        read.CommandText = """
            SELECT (SELECT COUNT(*) FROM game_accounts WHERE InnerId='a' AND Name='user' AND MihoyoSDK='fixture') = 1
               AND (SELECT COUNT(*) FROM __Extended_20241107151107_game_accounts WHERE InnerId='a' AND AttachUid='123456789') = 1
               AND (SELECT COUNT(*) FROM __Extended_20240830090102_cultivate_projects WHERE InnerId='p' AND AttachedUid='123456789') = 1
               AND (SELECT COUNT(*) FROM __Extended_20240830090102_avatar_infos WHERE InnerId='c' AND Info='old') = 1
               AND (SELECT COUNT(*) FROM __Extended_20241116142009_inventory_reliquaries WHERE InnerId='r' AND Level=18) = 1
               AND (SELECT COUNT(*) FROM __Extended_20241116142009_inventory_weapons WHERE InnerId='w' AND Level=25) = 1;
            """;
        Require(upgraded.Backup is not null && (long)read.ExecuteScalar()! == 1, "Historical inventory or retired fields lost");
        Console.WriteLine("PASS: isolated package, interrupted copies, absent selection, reinstall, retired inventory and account links.");
    }

    private static void ExpectFailure(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or SqliteException)
        {
            return;
        }

        throw new InvalidOperationException("Expected a safe refusal");
    }

    private static void Sql(string folder, string text)
    {
        using SqliteConnection connection = new(ConnectionString(folder));
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = text;
        command.ExecuteNonQuery();
    }

    private static void CheckContent(string folder)
    {
        using SqliteConnection check = new(ConnectionString(folder));
        check.Open();
        using SqliteCommand read = check.CreateCommand();
        read.CommandText = """
            SELECT (SELECT COUNT(*) FROM gacha_archives WHERE Uid='123456789') = 1
               AND (SELECT COUNT(*) FROM settings WHERE Value='retained') = 2
               AND (SELECT COUNT(*) FROM daily_notes WHERE UserId='u') = 1
               AND (SELECT COUNT(*) FROM users WHERE InnerId='u' AND IsSelected=1) = 1
               AND (SELECT COUNT(*) FROM game_accounts WHERE InnerId='a' AND Name='test' AND MihoyoSDK='fixture') = 1
               AND (SELECT COUNT(*) FROM object_cache WHERE "Key"='test') = 1;
            """;
        Require((long)read.ExecuteScalar()! == 1, "Data or account fields lost");
    }

    private static byte[] ReadOpenFile(string path)
    {
        using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        byte[] bytes = new byte[file.Length];
        file.ReadExactly(bytes);
        return bytes;
    }

    private static string Db(string folder) => Path.Combine(folder, DatabaseSchema.UserDatabaseFileName);

    private static string ConnectionString(string folder) =>
        new SqliteConnectionStringBuilder { DataSource = Db(folder), Pooling = false }.ToString();

    private static void Require(bool ok, string message)
    {
        if (!ok)
        {
            throw new InvalidOperationException(message);
        }
    }
}
