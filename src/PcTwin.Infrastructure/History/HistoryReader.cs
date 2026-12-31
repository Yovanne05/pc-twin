using Microsoft.Data.Sqlite;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Hardware;
using PcTwin.Core.History;

namespace PcTwin.Infrastructure.History;

/// <summary>Reads the history from the app, without any right to change it.</summary>
public sealed class HistoryReader(DataPaths paths)
{
    public HistoryStatus ReadStatus() => Read(
        connection =>
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT max(minute) FROM samples";
            return new HistoryStatus(
                command.ExecuteScalar() is long minute ? DateTimeOffset.FromUnixTimeSeconds(minute) : null,
                new FileInfo(paths.History).Length);
        },
        new HistoryStatus(null, 0));

    /// <summary>Hottest sensor of each component. Slow on a long period: not for the interface thread.</summary>
    public TemperatureHistory ReadTemperatures(HistoryRange range, DateTimeOffset now)
    {
        var window = HistoryWindow.Ending(now, range);
        var series = Read(connection => ReadSeries(connection, window), []);
        return new TemperatureHistory(range, window.From, window.To, (int)window.Step.TotalSeconds, series);
    }

    /// <summary>Compares the last days with some weeks ago. Slow: not for the interface thread.</summary>
    public IReadOnlyList<ThermalDrift> ReadThermalDrifts(DateTimeOffset now) =>
        Read(connection => ReadDrifts(connection, now), []);

    /// <summary>Highest power of the processor and the graphics card together, in watts. Slow: not for the interface thread.</summary>
    public int? ReadPeakPower(DateTimeOffset since) => Read<int?>(
        connection =>
        {
            using var command = connection.CreateCommand();
            command.CommandText = """
                WITH packages AS (
                    SELECT minute, component_name, max(max_value) AS watts
                    FROM samples JOIN sensors ON sensors.id = sensor_id
                    WHERE minute >= $since AND sensor_kind = 'Power' AND component_kind IN ('Cpu', 'Gpu')
                    GROUP BY minute, component_name
                ),
                totals AS (SELECT sum(watts) AS watts FROM packages GROUP BY minute)
                SELECT max(watts) FROM totals
                """;
            command.Parameters.AddWithValue("$since", since.ToUnixTimeSeconds());
            return command.ExecuteScalar() is double watts ? (int)Math.Round(watts) : null;
        },
        null);

    private static List<TemperatureSeries> ReadSeries(SqliteConnection connection, HistoryWindow window)
    {
        using var command = connection.CreateCommand();

        // Motherboard left out: unconnected probes report meaningless values.
        command.CommandText = """
            WITH hottest AS (
                SELECT component_name, component_kind, minute, max(average_value) AS average, max(max_value) AS peak
                FROM samples JOIN sensors ON sensors.id = sensor_id
                WHERE minute >= $from AND minute <= $to
                    AND sensor_kind = 'Temperature' AND component_kind <> 'Motherboard'
                GROUP BY component_name, component_kind, minute
            )
            SELECT component_name, component_kind, minute / $step * $step AS step, avg(average), max(peak)
            FROM hottest
            GROUP BY component_name, component_kind, step
            ORDER BY component_name, component_kind, step
            """;
        command.Parameters.AddWithValue("$from", window.From.ToUnixTimeSeconds());
        command.Parameters.AddWithValue("$to", window.To.ToUnixTimeSeconds());
        command.Parameters.AddWithValue("$step", (long)window.Step.TotalSeconds);

        var points = new List<(string Name, ComponentKind Kind, TemperaturePoint Point)>();
        using var row = command.ExecuteReader();
        while (row.Read())
        {
            points.Add((
                row.GetString(0),
                Enum.Parse<ComponentKind>(row.GetString(1)),
                new TemperaturePoint(
                    DateTimeOffset.FromUnixTimeSeconds(row.GetInt64(2)),
                    Math.Round(row.GetDouble(3), 1),
                    Math.Round(row.GetDouble(4), 1))));
        }

        return
        [
            .. points
                .GroupBy(point => (point.Name, point.Kind), point => point.Point)
                .OrderBy(series => series.Key.Kind)
                .Select(series => new TemperatureSeries(series.Key.Name, series.Key.Kind, [.. series])),
        ];
    }

    private static List<ThermalDrift> ReadDrifts(SqliteConnection connection, DateTimeOffset now)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            WITH minutes AS (
                SELECT component_name, component_kind, minute,
                    max(CASE sensor_kind WHEN 'Temperature' THEN average_value END) AS temperature,
                    max(CASE sensor_kind WHEN 'Load' THEN average_value END) AS load
                FROM samples JOIN sensors ON sensors.id = sensor_id
                WHERE component_kind IN ('Cpu', 'Gpu') AND sensor_kind IN ('Temperature', 'Load')
                    AND (minute >= $recent OR minute BETWEEN $oldest AND $newest)
                GROUP BY component_name, component_kind, minute
            )
            SELECT component_name, component_kind, minute >= $recent AS is_recent,
                min(9, CAST(load / 10 AS INTEGER)) AS band, avg(temperature), count(*)
            FROM minutes
            WHERE temperature IS NOT NULL AND load IS NOT NULL
            GROUP BY component_name, component_kind, is_recent, band
            """;
        var (oldest, newest) = ThermalDrift.ReferencePeriod;
        command.Parameters.AddWithValue("$recent", (now - ThermalDrift.RecentPeriod).ToUnixTimeSeconds());
        command.Parameters.AddWithValue("$oldest", (now - oldest).ToUnixTimeSeconds());
        command.Parameters.AddWithValue("$newest", (now - newest).ToUnixTimeSeconds());

        var bands = new List<(string Name, ComponentKind Kind, bool IsRecent, LoadBand Band)>();
        using var row = command.ExecuteReader();
        while (row.Read())
        {
            bands.Add((
                row.GetString(0),
                Enum.Parse<ComponentKind>(row.GetString(1)),
                row.GetBoolean(2),
                new LoadBand(row.GetInt32(3), row.GetDouble(4), row.GetInt32(5))));
        }

        return
        [
            .. bands
                .GroupBy(band => (band.Name, band.Kind))
                .Select(component => ThermalDrift.Compare(
                    component.Key.Name,
                    component.Key.Kind,
                    component.Where(band => !band.IsRecent).Select(band => band.Band),
                    component.Where(band => band.IsRecent).Select(band => band.Band)))
                .OfType<ThermalDrift>(),
        ];
    }

    private T Read<T>(Func<SqliteConnection, T> read, T empty)
    {
        if (!File.Exists(paths.History))
        {
            return empty;
        }

        try
        {
            using var connection = HistoryDatabase.OpenForReading(paths.History);
            return read(connection);
        }
        catch (Exception exception) when (exception is SqliteException or IOException)
        {
            // Being created, or waiting for the service to repair it after a power cut.
            return empty;
        }
    }
}
