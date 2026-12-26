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

        DatabaseSchema.Upgrade(ConnectionString(source), "20251001045335_GameAccountAddMacAddressAndMid");
        DatabaseSchema.Upgrade(ConnectionString(destination));
        byte[] existing = File.ReadAllBytes(Db(destination));
        string pending = Path.Combine(destination, DatabaseSchema.PendingUserDatabaseFileName);
        using (SqliteConnection writer = new(ConnectionString(source)))
        {
            writer.Open();
            using SqliteCommand write = writer.CreateCommand();
            write.CommandText = """
                PRAGMA journal_mode = WAL;
                INSERT INTO settings VALUES ('Snap::Hutao::GachaLog::Test', 'retained');
                INSERT INTO settings VALUES ('Snap::Hutao::Account::Test', 'discard');
                INSERT INTO users (InnerId, IsSelected) VALUES ('u', 1);
                INSERT INTO daily_notes (InnerId, DailyTaskNotify, DailyTaskNotifySuppressed, ExpeditionNotify,
                    ExpeditionNotifySuppressed, HomeCoinNotifySuppressed, HomeCoinNotifyThreshold, ResinNotifySuppressed,
                    ResinNotifyThreshold, TransformerNotify, TransformerNotifySuppressed, Uid, UserId)
                    VALUES ('n', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '123456789', 'u');
                INSERT INTO game_accounts (InnerId, "Index", MihoyoSDK, Name, Type) VALUES ('a', 1, 'test', 'test', 0);
                INSERT INTO object_cache ("Key", ExpireTime) VALUES ('test', '2020-01-01');
                INSERT INTO gacha_archives (InnerId, IsSelected, Uid) VALUES ('g', 1, '123456789');
                """;
            write.ExecuteNonQuery();
            byte[] originalBytes = ReadOpenFile(Db(source));
            byte[] wal = ReadOpenFile(Db(source) + "-wal");
            DatabaseSchema.StageUserDatabaseImport(source, destination);
            Require(originalBytes.SequenceEqual(ReadOpenFile(Db(source))) && wal.SequenceEqual(ReadOpenFile(Db(source) + "-wal")),
                "Import changed source files");
            Require(existing.SequenceEqual(File.ReadAllBytes(Db(destination))), "Active database replaced before restart");
            write.CommandText = "SELECT COUNT(*) FROM users";
            Require((long)write.ExecuteScalar()! == 1, "Source user was removed");
        }

        byte[] staged = File.ReadAllBytes(pending);
        try
        {
            DatabaseSchema.StageUserDatabaseImport(original, destination);
            throw new InvalidOperationException("Database without history was accepted");
        }
        catch (InvalidDataException)
        {
            Require(staged.SequenceEqual(File.ReadAllBytes(pending)), "Failed import destroyed previous staged copy");
        }

        DatabaseSchema.ApplyPendingUserDatabaseImport(Db(destination));
        Require(!File.Exists(pending), "Staged file still present");
        string backup = Directory.GetFiles(destination, "Userdata.before-import-*.db").Single();
        Require(existing.SequenceEqual(File.ReadAllBytes(backup)), "Backup differs from original destination");
        Require(DatabaseSchema.Upgrade(ConnectionString(destination)) == 0, "Imported schema is outdated");
        using SqliteConnection check = new(ConnectionString(destination));
        check.Open();
        using SqliteCommand read = check.CreateCommand();
        read.CommandText = """
            SELECT (SELECT COUNT(*) FROM gacha_archives WHERE Uid='123456789') = 1
               AND (SELECT COUNT(*) FROM settings) = 1
               AND (SELECT COUNT(*) FROM settings WHERE Value='retained') = 1
               AND NOT EXISTS(SELECT 1 FROM daily_notes)
               AND NOT EXISTS(SELECT 1 FROM users)
               AND NOT EXISTS(SELECT 1 FROM game_accounts)
               AND NOT EXISTS(SELECT 1 FROM object_cache);
            """;
        Require((long)read.ExecuteScalar()! == 1, "Record retention or sign-out failed");
        Console.WriteLine("PASS: previous installations, WAL snapshot, independent source, sign-out, failure isolation and restart backup.");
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
