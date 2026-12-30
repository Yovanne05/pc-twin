namespace PcTwin.Contracts.Hardware;

public sealed record HardwareComponent(
    string Id,
    string Name,
    ComponentKind Kind,
    IReadOnlyList<SensorReading> Sensors);
