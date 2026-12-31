using PcTwin.Core.Diagnostics;
using PcTwin.Core.Hardware;
using PcTwin.Core.History;
using PcTwin.Infrastructure.History;
using PcTwin.Integration.Tests.Support;

namespace PcTwin.Integration.Tests.History;

/// <summary>Real SQLite file, written by the real writer.</summary>
public sealed class HistoryReaderTests : IDisposable
{
    private static readonly DateTimeOffset _now = new(2026, 12, 30, 18, 0, 0, TimeSpan.Zero);

    private readonly TemporaryData _data = new();

    public void Dispose() => _data.Dispose();

    [Fact]
    public void ReadTemperatures_NoHistory_IsEmpty() =>
        Assert.Empty(new HistoryReader(_data.Paths).ReadTemperatures(HistoryRange.Hour, _now).Series);

    [Fact]
    public void ReadTemperatures_SeveralSensors_FollowsTheHottest()
    {
        Save(_now.AddMinutes(-5), Temperature("core", 50, 60), Temperature("ccd", 55, 58), Load(20));

        var series = Assert.Single(new HistoryReader(_data.Paths).ReadTemperatures(HistoryRange.Hour, _now).Series);

        Assert.Equal(("Test CPU", ComponentKind.Cpu), (series.ComponentName, series.ComponentKind));
        Assert.Equal([new TemperaturePoint(_now.AddMinutes(-5), 55, 60)], series.Points);
    }

    [Fact]
    public void ReadTemperatures_OneDay_GroupsTenMinutesAndLeavesTheRestOut()
    {
        Save(_now.AddMinutes(-20), Temperature("core", 40, 45));
        Save(_now.AddMinutes(-11), Temperature("core", 60, 80));
        Save(_now.AddDays(-2), Temperature("core", 90, 95));

        var series = Assert.Single(new HistoryReader(_data.Paths).ReadTemperatures(HistoryRange.Day, _now).Series);

        Assert.Equal([new TemperaturePoint(_now.AddMinutes(-20), 50, 80)], series.Points);
    }

    [Fact]
    public void ReadThermalDrifts_HotterAtTheSameLoad_IsMeasured()
    {
        for (var minute = 0; minute < 120; minute++)
        {
            Save(_now.AddDays(-60).AddMinutes(minute), Temperature("core", 60, 62), Load(55));
            Save(_now.AddDays(-1).AddMinutes(minute), Temperature("core", 70, 72), Load(52));
        }

        // Between both periods: must not count.
        Save(_now.AddDays(-15), Temperature("core", 99, 99), Load(55));

        Assert.Equal(
            [new ThermalDrift("Test CPU", ComponentKind.Cpu, 10)],
            new HistoryReader(_data.Paths).ReadThermalDrifts(_now));
    }

    [Fact]
    public void ReadPeakPower_ProcessorAndCard_AreAddedInTheSameMinute()
    {
        Assert.Null(new HistoryReader(_data.Paths).ReadPeakPower(_now.AddDays(-30)));

        Save(_now.AddDays(-1), Power(ComponentKind.Cpu, 70), Power(ComponentKind.Gpu, 200));
        Save(_now, Power(ComponentKind.Cpu, 90), Power(ComponentKind.Gpu, 30));
        Save(_now.AddDays(-40), Power(ComponentKind.Gpu, 900));

        Assert.Equal(270, new HistoryReader(_data.Paths).ReadPeakPower(_now.AddDays(-30)));
    }

    private static MeasureSummary Power(ComponentKind kind, double watts) =>
        new($"Test {kind}", kind, $"{kind}/power", "Package", SensorKind.Power, watts / 2, watts / 2, watts, 12);

    private void Save(DateTimeOffset minute, params MeasureSummary[] measures) =>
        new HistoryWriter(_data.Paths).Save(sessionId: 1, new MinuteSummary(minute, measures), minute);

    private static MeasureSummary Temperature(string sensor, double average, double max) =>
        new("Test CPU", ComponentKind.Cpu, sensor, sensor, SensorKind.Temperature, average, average, max, 12);

    private static MeasureSummary Load(double value) =>
        new("Test CPU", ComponentKind.Cpu, "load", "CPU Total", SensorKind.Load, value, value, value, 12);
}
