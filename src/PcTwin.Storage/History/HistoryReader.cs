using Microsoft.Data.Sqlite;

namespace PcTwin.Storage.History;

public sealed record HistoryStatus(DateTimeOffset? LastRecordedAt, long SizeBytes);

/// <summary>Reads the history from the app, without any right to change it.</summary>
public sealed class HistoryReader(DataPaths paths)
{
    private static readonly HistoryStatus _empty = new(null, 0);

    public HistoryStatus ReadStatus()
    {
        var file = new FileInfo(paths.History);
        if (!file.Exists)
        {
            return _empty;
        }

        try
        {
            using var connection = HistoryDatabase.OpenForReading(paths.History);
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT max(minute) FROM samples";
            return new HistoryStatus(
                command.ExecuteScalar() is long minute ? DateTimeOffset.FromUnixTimeSeconds(minute) : null,
                file.Length);
        }
        catch (Exception exception) when (exception is SqliteException or IOException)
        {
            // Being created, or waiting for the service to repair it after a power cut.
            return _empty;
        }
    }
}
