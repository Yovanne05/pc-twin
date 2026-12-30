namespace PcTwin.Core.Hardware;

public sealed record SensorReading(string Id, string Name, SensorKind Kind, double Value);
