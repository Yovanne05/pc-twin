using System.Globalization;
using Microsoft.Data.Sqlite;

namespace PcTwin.Infrastructure.History;

/// <summary>Opens the history file and brings its tables up to date.</summary>
internal static class HistoryDatabase
{
    // One entry per version of the tables: only ever add at the end.
    private static readonly string[] _migrations =
    [
        """
        CREATE TABLE sessions (
            id INTEGER PRIMARY KEY,
            started_at INTEGER NOT NULL,
            last_seen_at INTEGER NOT NULL
        ) STRICT;
        CREATE TABLE sensors (
            id INTEGER PRIMARY KEY,
            sensor_key TEXT NOT NULL,
            sensor_name TEXT NOT NULL,
            sensor_kind TEXT NOT NULL,
            component_name TEXT NOT NULL,
            component_kind TEXT NOT NULL,
            UNIQUE (sensor_key, component_name)
        ) STRICT;
        CREATE TABLE samples (
            sensor_id INTEGER NOT NULL REFERENCES sensors (id),
            minute INTEGER NOT NULL,
            min_value REAL NOT NULL,
            average_value REAL NOT NULL,
            max_value REAL NOT NULL,
            value_count INTEGER NOT NULL,
            PRIMARY KEY (sensor_id, minute)
        ) STRICT, WITHOUT ROWID;
        CREATE INDEX samples_by_minute ON samples (minute);
        """,
    ];

    public static SqliteConnection OpenForWriting(string path)
    {
        var connection = Open(path, SqliteOpenMode.ReadWriteCreate);
        try
        {
            Migrate(connection);
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public static SqliteConnection OpenForReading(string path) => Open(path, SqliteOpenMode.ReadOnly);

    private static SqliteConnection Open(string path, SqliteOpenMode mode)
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = mode,
            ForeignKeys = true,
            // One access per minute: a pool would only keep the file locked.
            Pooling = false,
            DefaultTimeout = 5,
        }.ToString());
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    private static void Migrate(SqliteConnection connection)
    {
        // Default journal on purpose: with WAL, the app could not read without write access to the folder.
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version";
        var version = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        if (version > _migrations.Length)
        {
            throw new InvalidDataException($"History version {version} comes from a newer PC Twin.");
        }

        for (var index = version; index < _migrations.Length; index++)
        {
            using var transaction = connection.BeginTransaction();
            command.Transaction = transaction;
            command.CommandText = $"{_migrations[index]} PRAGMA user_version = {index + 1};";
            command.ExecuteNonQuery();
            transaction.Commit();
        }
    }
}
