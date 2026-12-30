using PcTwin.Contracts.Hardware;

namespace PcTwin.Storage.History;

/// <summary>Everything recorded during one minute.</summary>
public sealed record MinuteSummary(DateTimeOffset Minute, IReadOnlyList<MeasureSummary> Measures);

public sealed record MeasureSummary(
    string ComponentName,
    ComponentKind ComponentKind,
    string SensorId,
    string SensorName,
    SensorKind SensorKind,
    double Min,
    double Average,
    double Max,
    int Count);
