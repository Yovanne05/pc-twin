using PcTwin.Core.Hardware;

namespace PcTwin.Core.History;

/// <summary>Curves of the history screen. Its JSON shape is locked by tests/fixtures/temperature-history.json.</summary>
public sealed record TemperatureHistory(
    HistoryRange Range,
    DateTimeOffset From,
    DateTimeOffset To,
    int StepSeconds,
    IReadOnlyList<TemperatureSeries> Series);

/// <summary>Hottest sensor of one component over time. A missing point means that the PC was off.</summary>
public sealed record TemperatureSeries(
    string ComponentName,
    ComponentKind ComponentKind,
    IReadOnlyList<TemperaturePoint> Points);

public sealed record TemperaturePoint(DateTimeOffset At, double Average, double Max);
