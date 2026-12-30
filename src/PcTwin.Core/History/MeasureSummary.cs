using PcTwin.Core.Hardware;

namespace PcTwin.Core.History;

/// <summary>One sensor during one minute.</summary>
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
