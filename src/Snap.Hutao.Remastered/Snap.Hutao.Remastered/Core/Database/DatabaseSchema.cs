// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.Data.Sqlite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Snap.Hutao.Remastered.Core.Database;

internal static class DatabaseSchema
{
    public const string UserDatabaseFileName = "Userdata.db";

    public const string PendingUserDatabaseFileName = "Userdata.pending-import.db";

    public static int Upgrade(string connectionString, string? targetMigration = null)
    {
        return Upgrade(connectionString, targetMigration, requireHistory: false);
    }

    public static bool HasUserDatabase(string directory)
    {
        string path = Path.Combine(directory, UserDatabaseFileName);
        return File.Exists(path) || HasJournalFiles(path);
    }

    // The old pending file may contain a filtered 2.1.6 import. Never apply it
    // over a real database. It is retained with the original snapshots.
    internal static bool HasJournalFiles(string databasePath)
    {
        return File.Exists(databasePath + "-wal") || File.Exists(databasePath + "-shm") || File.Exists(databasePath + "-journal");
    }

    public static bool IsCurrent(string path, bool verifyIntegrity)
    {
        using SqliteConnection connection = OpenExisting(path, SqliteOpenMode.ReadOnly);
        if (verifyIntegrity)
        {
            CheckIntegrity(connection);
        }

        if (!HasCurrentLayout(connection, null))
        {
            return false;
        }

        // A file without EF metadata may still have the exact schema used by the
        // application. Never stamp a new history onto that database.
        using SqliteCommand check = connection.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM sqlite_schema WHERE type='table' AND name='__EFMigrationsHistory';";
        if ((long)check.ExecuteScalar()! != 0)
        {
            check.CommandText = "SELECT COUNT(*) FROM __EFMigrationsHistory;";
            if ((long)check.ExecuteScalar()! > DatabaseMigrations.All.Length)
            {
                throw new InvalidDataException("This database was created by a newer version of Snap Hutao.");
            }
        }

        return true;
    }

    public static int UpgradeExisting(string path)
    {
        using SqliteConnection connection = OpenExisting(path, SqliteOpenMode.ReadWrite);
        return Upgrade(connection, targetMigration: null, requireHistory: true);
    }

    public static void ConsolidateSnapshot(string path)
    {
        using SqliteConnection connection = OpenExisting(path, SqliteOpenMode.ReadWrite);
        CheckIntegrity(connection);
        SetDeleteJournalMode(connection);
    }

    private static SqliteConnection OpenExisting(string path, SqliteOpenMode mode)
    {
        SqliteConnection connection = new(new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = mode,
            Pooling = false,
            ForeignKeys = false,
            DefaultTimeout = 4,
        }.ToString());
        try
        {
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "PRAGMA trusted_schema = OFF;";
            command.ExecuteNonQuery();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    private static void CheckIntegrity(SqliteConnection connection)
    {
        using SqliteCommand check = connection.CreateCommand();
        check.CommandText = "PRAGMA integrity_check;";
        if (check.ExecuteScalar() is not "ok")
        {
            throw new InvalidDataException("The SQLite integrity check failed. The database cannot be opened safely.");
        }
    }

    private static bool HasCurrentLayout(SqliteConnection connection, SqliteTransaction? transaction)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT t.name || '.' || c.name || ':' || c.type || ':' || c.pk || ':' || c."notnull"
            FROM sqlite_schema t, pragma_table_info(t.name) c
            WHERE t.type = 'table' AND t.name NOT LIKE 'sqlite_%' AND t.name NOT LIKE '__EFMigrations%';
            """;
        using SqliteDataReader reader = command.ExecuteReader();
        HashSet<string> found = new(StringComparer.OrdinalIgnoreCase);
        while (reader.Read())
        {
            found.Add(reader.GetString(0));
        }

        return DatabaseMigrations.RequiredColumns.All(found.Contains);
    }

    // Check protected row counts inside the same transaction so any destructive
    // or incomplete upgrade rolls back before it touches the active database.
    private static Dictionary<string, long> ReadCounts(SqliteConnection connection, SqliteTransaction transaction)
    {
        Dictionary<string, long> counts = [];
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        // Include every live table and both names used before the 2022
        // rename. Table identifiers come only from the compiled catalog.
        IEnumerable<string> names = DatabaseMigrations.RequiredColumns.Select(column => column[..column.IndexOf('.')])
            .Distinct(StringComparer.Ordinal).Concat(["GachaArchives", "GachaItems"]);
        foreach (string name in names)
        {
            command.CommandText = $"SELECT COUNT(*) FROM sqlite_schema WHERE type = 'table' AND name = '{name}';";
            if ((long)command.ExecuteScalar()! == 0)
            {
                continue;
            }

            command.CommandText = $"SELECT COUNT(*) FROM \"{name}\";";
            string key = name switch
            {
                "GachaItems" or "beyond_gacha_items" => "gacha_items",
                "GachaArchives" => "gacha_archives",
                _ => name,
            };
            counts[key] = counts.GetValueOrDefault(key) + (long)command.ExecuteScalar()!;
        }

        return counts;
    }

    // The original EF scripts retire data that no longer has a UI. Retain it
    // with the original row keys inside the same transaction. Renames (including
    // the old account column) are already lossless and need no extra storage.
    private static void PreserveRetiredFields(SqliteConnection connection, SqliteTransaction transaction, string migration)
    {
        switch (migration)
        {
            case "20230506065837_RemoveDailyNoteEntryShowInHomeWidget":
                Save("daily_notes", "InnerId, ShowInHomeWidget");
                break;
            case "20240830090102_NewCharacterDetail":
                Save("avatar_infos", "InnerId, CalculatorRefreshTime, GameRecordRefreshTime, Info, ShowcaseRefreshTime");
                Save("cultivate_projects", "InnerId, AttachedUid");
                break;
            case "20241107151107_AddRoleCombatEntry":
                Save("game_accounts", "InnerId, AttachUid");
                break;
            case "20241116142009_RemoveUnusedInventories":
                Save("inventory_reliquaries", "*");
                Save("inventory_weapons", "*");
                break;
            case "20260605104919_AddBeyondGachaItemQueryType":
                Save("beyond_gacha_items", "InnerId, ItemName, ItemType");
                break;
            case "20260710141127_RemoveUidInBeyondGachaItem":
                Save("beyond_gacha_items", "InnerId, RankType, Uid");
                break;
        }

        void Save(string table, string columns)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = $"SELECT EXISTS (SELECT 1 FROM {table});";
            if ((long)command.ExecuteScalar()! != 0)
            {
                // A name conflict must roll back, never replace a prior archive.
                Execute(connection, transaction, $"CREATE TABLE __Extended_{migration[..14]}_{table} AS SELECT {columns} FROM {table};");
            }
        }
    }

    public static void CopyUserDatabase(string sourcePath, string destinationPath)
    {
        SqliteConnectionStringBuilder builder = new() { DataSource = destinationPath, Pooling = false };
        using SqliteConnection destination = new(builder.ToString());
        destination.Open();
        CopyUserDatabase(sourcePath, destination);
        SetDeleteJournalMode(destination);
    }

    private static void CopyUserDatabase(string sourcePath, SqliteConnection destination)
    {
        SqliteConnectionStringBuilder builder = new()
        {
            DataSource = sourcePath,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false,
        };
        using SqliteConnection source = new(builder.ToString());
        source.Open();
        source.BackupDatabase(destination);
    }

    private static void SetDeleteJournalMode(SqliteConnection connection)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "PRAGMA journal_mode = DELETE;";
        if (command.ExecuteScalar() is not "delete")
        {
            throw new InvalidDataException("Could not close the database journal.");
        }
    }

    private static int Upgrade(string connectionString, string? targetMigration, bool requireHistory)
    {
        // SQLite cannot change foreign_keys inside a transaction. Table rebuilds need
        // it disabled on this private connection; all constraints are checked before commit.
        SqliteConnectionStringBuilder builder = new(connectionString) { ForeignKeys = false, Pooling = false };
        using SqliteConnection connection = new(builder.ToString());
        connection.Open();

        return Upgrade(connection, targetMigration, requireHistory);
    }

    private static int Upgrade(SqliteConnection connection, string? targetMigration, bool requireHistory)
    {
        int targetCount = DatabaseMigrations.All.Length;
        if (targetMigration is not null)
        {
            int index = Array.FindIndex(DatabaseMigrations.All, migration => migration.Id == targetMigration);
            if (index < 0)
            {
                throw new ArgumentException("The target database migration is unknown.", nameof(targetMigration));
            }
            targetCount = index + 1;
        }

        // The write lock precedes the history read, so concurrent app starts cannot both
        // decide that the same migration is pending. Disposal rolls back every failure.
        using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);
        List<string> applied = ReadHistory(connection, transaction);
        if (requireHistory && applied.Count == 0)
        {
            throw new InvalidDataException("The selected database has no Snap Hutao migration history.");
        }

        if (applied.Count > targetCount)
        {
            throw new InvalidDataException($"This build cannot accept the database migration history: the database has {applied.Count} records ending at '{applied[^1]}'; the requested target recognizes {targetCount} records ending at '{DatabaseMigrations.All[targetCount - 1].Id}'. Unknown histories and schema downgrades are not supported. The database was not changed.");
        }
        for (int index = 0; index < applied.Count; index++)
        {
            if (applied[index] != DatabaseMigrations.All[index].Id)
            {
                throw new InvalidDataException($"The database migration history is unknown or incomplete: record {index + 1} is '{applied[index]}', expected '{DatabaseMigrations.All[index].Id}'. The database was not changed.");
            }
        }

        if (applied.Count == targetCount)
        {
            if (requireHistory && !HasCurrentLayout(connection, transaction))
            {
                throw new InvalidDataException("The database schema is incomplete despite its migration history.");
            }

            transaction.Commit();
            return 0;
        }

        Execute(connection, transaction, """
            CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
                "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                "ProductVersion" TEXT NOT NULL
            );
            """);

        Dictionary<string, long>? before = requireHistory ? ReadCounts(connection, transaction) : null;
        for (int index = applied.Count; index < targetCount; index++)
        {
            DatabaseMigration migration = DatabaseMigrations.All[index];
            string sql = ReadScript(migration);
            if (requireHistory)
            {
                PreserveRetiredFields(connection, transaction, migration.Id);
            }

            if (!string.IsNullOrWhiteSpace(sql)) Execute(connection, transaction, sql);
            using SqliteCommand history = connection.CreateCommand();
            history.Transaction = transaction;
            history.CommandText = "INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ($id, $version);";
            history.Parameters.AddWithValue("$id", migration.Id);
            history.Parameters.AddWithValue("$version", DatabaseMigrations.EfProductVersion);
            history.ExecuteNonQuery();
        }

        using (SqliteCommand check = connection.CreateCommand())
        {
            check.Transaction = transaction;
            check.CommandText = "PRAGMA foreign_key_check;";
            using SqliteDataReader reader = check.ExecuteReader();
            if (reader.Read())
            {
                throw new InvalidDataException($"Database migration would leave an invalid foreign key in table '{reader.GetString(0)}'. All changes were rolled back.");
            }
        }

        if (before is not null)
        {
            Dictionary<string, long> after = ReadCounts(connection, transaction);
            if (!HasCurrentLayout(connection, transaction) || before.Any(pair => after.GetValueOrDefault(pair.Key) < pair.Value))
            {
                throw new InvalidDataException("The database upgrade could not preserve the existing records. All changes were rolled back.");
            }
        }

        transaction.Commit();
        return targetCount - applied.Count;
    }

    private static List<string> ReadHistory(SqliteConnection connection, SqliteTransaction transaction)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT COUNT(*) FROM sqlite_schema WHERE type = 'table' AND name = '__EFMigrationsHistory';";
        if ((long)command.ExecuteScalar()! == 0)
        {
            command.CommandText = "SELECT COUNT(*) FROM sqlite_schema WHERE type = 'table' AND name NOT LIKE 'sqlite_%' AND name != '__EFMigrationsLock';";
            if ((long)command.ExecuteScalar()! != 0)
            {
                throw new InvalidDataException("A nonempty database has no migration history. It was not changed.");
            }
            return [];
        }

        command.CommandText = "SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId COLLATE BINARY;";
        using SqliteDataReader reader = command.ExecuteReader();
        List<string> result = [];
        while (reader.Read())
        {
            result.Add(reader.GetString(0));
        }
        return result;
    }

    private static string ReadScript(DatabaseMigration migration)
    {
        using Stream stream = typeof(DatabaseSchema).Assembly.GetManifestResourceStream(migration.ResourceName)
            ?? throw new InvalidDataException($"Database migration resource '{migration.Id}' is missing.");
        using StreamReader reader = new(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        string sql = reader.ReadToEnd().Replace("\r\n", "\n");
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sql)));
        if (hash != migration.Sha256)
        {
            throw new InvalidDataException($"Database migration resource '{migration.Id}' failed its integrity check.");
        }
        return sql;
    }

    private static void Execute(SqliteConnection connection, SqliteTransaction transaction, string sql)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}

internal sealed record DatabaseMigration(string Id, string ResourceName, string Sha256);
