using Microsoft.Data.Sqlite;
using PcTwin.Core.History;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;
using PcTwin.Integration.Tests.Support;
using PcTwin.Service.History;

namespace PcTwin.Integration.Tests.History;

/// <summary>Recorder writing in a real SQLite file; only the sensors and the clock are fake.</summary>
public sealed class HistoryRecorderTests : IDisposable
{
    private static readonly DateTimeOffset _start = new(2026, 12, 30, 18, 0, 0, TimeSpan.Zero);

    private readonly TemporaryData _data = new();
    private readonly ManualTime _time = new(_start);
    private readonly StubSensorReader _reader;
    private readonly SettingsFile _settings;

    public HistoryRecorderTests()
    {
        _reader = new StubSensorReader(_time);
        _settings = new SettingsFile(_data.Paths);
    }

    public void Dispose() => _data.Dispose();

    [Fact]
    public void Tick_HistoryOff_ReadsNoSensorAndCreatesNoFile()
    {
        CreateRecorder().Tick();

        Assert.Equal(0, _reader.ReadCount);
        Assert.False(File.Exists(_data.Paths.History));
    }

    [Fact]
    public void Tick_MinuteCompleted_SavesItsMinimumAverageAndMaximum()
    {
        TurnHistory(on: true);
        var recorder = CreateRecorder();

        RecordTemperatures(recorder, 40, 50, 90);
        _time.Advance(TimeSpan.FromMinutes(1));
        recorder.Tick();

        Assert.Equal((40d, 60d, 90d, 3L), ReadTemperature(_start));
    }

    [Fact]
    public void Tick_ManySensors_KeepsOnlyTheUsefulAndReadOnes()
    {
        TurnHistory(on: true);
        var recorder = CreateRecorder();

        recorder.Tick();
        recorder.Stop();

        Assert.Equal("CPU Total,Core", Query("SELECT group_concat(sensor_name) FROM (SELECT sensor_name FROM sensors ORDER BY sensor_name)"));
    }

    [Fact]
    public void Tick_HistoryTurnedOff_SavesTheMinuteInProgressThenStops()
    {
        TurnHistory(on: true);
        var recorder = CreateRecorder();
        recorder.Tick();

        TurnHistory(on: false);
        recorder.Tick();
        recorder.Tick();

        Assert.Equal(1, _reader.ReadCount);
        Assert.Equal((50d, 50d, 50d, 1L), ReadTemperature(_start));
    }

    [Fact]
    public void Tick_RestartedInTheSameMinute_MergesBothParts()
    {
        TurnHistory(on: true);
        var first = CreateRecorder();
        RecordTemperatures(first, 40, 60);
        first.Stop();

        var second = CreateRecorder();
        RecordTemperatures(second, 80);
        second.Stop();

        Assert.Equal((40d, 60d, 80d, 3L), ReadTemperature(_start));
        Assert.Equal(2L, Query("SELECT count(*) FROM sessions"));
    }

    [Fact]
    public void Tick_OldRecords_AreDeleted()
    {
        TurnHistory(on: true);
        var recorder = CreateRecorder();
        recorder.Tick();
        recorder.Stop();

        _time.Advance(TimeSpan.FromDays(366));
        recorder.Tick();
        recorder.Stop();

        Assert.Equal(_time.GetUtcNow().ToUnixTimeSeconds(), Query("SELECT min(minute) FROM samples"));
        Assert.Equal(1L, Query("SELECT count(*) FROM sessions"));
    }

    [Fact]
    public void ReadStatus_AfterARecord_GivesItsDate()
    {
        var reader = new HistoryReader(_data.Paths);
        Assert.Equal(new HistoryStatus(null, 0), reader.ReadStatus());

        TurnHistory(on: true);
        var recorder = CreateRecorder();
        recorder.Tick();
        recorder.Stop();

        var status = reader.ReadStatus();
        Assert.Equal(_start, status.LastRecordedAt);
        Assert.True(status.SizeBytes > 0);
    }

    [Fact]
    public void ReadStatus_DamagedFile_IsReportedAsEmpty()
    {
        File.WriteAllText(_data.Paths.History, "not a database, and long enough to be read as a header");

        Assert.Null(new HistoryReader(_data.Paths).ReadStatus().LastRecordedAt);
    }

    private HistoryRecorder CreateRecorder() => new(
        _reader, _settings, new HistoryWriter(_data.Paths), new HistoryRecorderOptions { PrepareFolder = () => { } }, _time);

    private void TurnHistory(bool on) => _settings.Write(new ServiceSettings(on));

    private void RecordTemperatures(HistoryRecorder recorder, params double[] temperatures)
    {
        foreach (var temperature in temperatures)
        {
            _reader.Temperature = temperature;
            recorder.Tick();
        }
    }

    private (double Min, double Average, double Max, long Count) ReadTemperature(DateTimeOffset minute)
    {
        using var connection = OpenDatabase();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT min_value, average_value, max_value, value_count
            FROM samples JOIN sensors ON sensors.id = sensor_id
            WHERE sensor_kind = 'Temperature' AND minute = $minute
            """;
        command.Parameters.AddWithValue("$minute", minute.ToUnixTimeSeconds());
        using var row = command.ExecuteReader();
        Assert.True(row.Read());
        return (row.GetDouble(0), Math.Round(row.GetDouble(1), 6), row.GetDouble(2), row.GetInt64(3));
    }

    private object? Query(string sql)
    {
        using var connection = OpenDatabase();
        using var command = connection.CreateCommand();
#pragma warning disable CA2100 // Constant texts of this test.
        command.CommandText = sql;
#pragma warning restore CA2100
        return command.ExecuteScalar();
    }

    private SqliteConnection OpenDatabase()
    {
        var connection = new SqliteConnection($"Data Source={_data.Paths.History};Mode=ReadOnly;Pooling=False");
        connection.Open();
        return connection;
    }
}
