using Microsoft.Data.Sqlite;
using PcTwin.Core.Hardware;
using PcTwin.Core.History;

namespace PcTwin.Infrastructure.History;

/// <summary>Records the measures. Only the service uses it: the app has no write access to the file.</summary>
public sealed class HistoryWriter(DataPaths paths)
{
    /// <summary>A session runs from the start of the recording to its last minute. Returns its identifier.</summary>
    public long StartSession(DateTimeOffset now)
    {
        using var connection = HistoryDatabase.OpenForWriting(paths.History);
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO sessions (started_at, last_seen_at) VALUES ($now, $now) RETURNING id";
        command.Parameters.AddWithValue("$now", now.ToUnixTimeSeconds());
        return (long)command.ExecuteScalar()!;
    }

    public void Save(long sessionId, MinuteSummary summary, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(summary);
        using var connection = HistoryDatabase.OpenForWriting(paths.History);
        using var transaction = connection.BeginTransaction();
        foreach (var measure in summary.Measures)
        {
            SaveSample(connection, transaction, SaveSensor(connection, transaction, measure), summary.Minute, measure);
        }

        Execute(
            connection,
            transaction,
            "UPDATE sessions SET last_seen_at = $now WHERE id = $id",
            ("$now", now.ToUnixTimeSeconds()),
            ("$id", sessionId));
        transaction.Commit();
    }

    public void DeleteBefore(DateTimeOffset limit)
    {
        using var connection = HistoryDatabase.OpenForWriting(paths.History);
        using var transaction = connection.BeginTransaction();
        var seconds = limit.ToUnixTimeSeconds();
        Execute(connection, transaction, "DELETE FROM samples WHERE minute < $limit", ("$limit", seconds));
        Execute(connection, transaction, "DELETE FROM sessions WHERE last_seen_at < $limit", ("$limit", seconds));
        transaction.Commit();
    }

    private static long SaveSensor(SqliteConnection connection, SqliteTransaction transaction, MeasureSummary measure)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        // The update changes nothing, but makes RETURNING work for a known sensor.
        command.CommandText = """
            INSERT INTO sensors (sensor_key, sensor_name, sensor_kind, component_name, component_kind)
            VALUES ($key, $name, $kind, $componentName, $componentKind)
            ON CONFLICT (sensor_key, component_name) DO UPDATE SET sensor_name = excluded.sensor_name
            RETURNING id
            """;
        command.Parameters.AddWithValue("$key", measure.SensorId);
        command.Parameters.AddWithValue("$name", measure.SensorName);
        command.Parameters.AddWithValue("$kind", measure.SensorKind.ToString());
        command.Parameters.AddWithValue("$componentName", measure.ComponentName);
        command.Parameters.AddWithValue("$componentKind", measure.ComponentKind.ToString());
        return (long)command.ExecuteScalar()!;
    }

    // The same minute comes twice when the service restarts quickly: merge both parts.
    private static void SaveSample(
        SqliteConnection connection,
        SqliteTransaction transaction,
        long sensorId,
        DateTimeOffset minute,
        MeasureSummary measure) => Execute(
            connection,
            transaction,
            """
            INSERT INTO samples (sensor_id, minute, min_value, average_value, max_value, value_count)
            VALUES ($sensor, $minute, $min, $average, $max, $count)
            ON CONFLICT (sensor_id, minute) DO UPDATE SET
                min_value = min(min_value, excluded.min_value),
                average_value = (average_value * value_count + excluded.average_value * excluded.value_count)
                    / (value_count + excluded.value_count),
                max_value = max(max_value, excluded.max_value),
                value_count = value_count + excluded.value_count
            """,
            ("$sensor", sensorId),
            ("$minute", minute.ToUnixTimeSeconds()),
            ("$min", measure.Min),
            ("$average", measure.Average),
            ("$max", measure.Max),
            ("$count", measure.Count));

    private static void Execute(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string sql,
        params ReadOnlySpan<(string Name, object Value)> parameters)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
#pragma warning disable CA2100 // Only constant texts of this class: values always go through parameters.
        command.CommandText = sql;
#pragma warning restore CA2100
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }

        command.ExecuteNonQuery();
    }
}
