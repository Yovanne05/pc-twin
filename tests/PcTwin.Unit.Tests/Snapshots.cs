using PcTwin.Core.Hardware;

namespace PcTwin.Unit.Tests;

internal static class Snapshots
{
    public static readonly DateTimeOffset CapturedAt = new(2026, 12, 30, 18, 0, 0, TimeSpan.Zero);

    public static HardwareSnapshot Of(params HardwareComponent[] components) =>
        new(HardwareSnapshot.CurrentProtocolVersion, CapturedAt, components, Frames: []);

    public static HardwareComponent Component(ComponentKind kind, params double[] temperatures) =>
        new($"/{kind}/0", kind.ToString(), kind, [.. temperatures.Select(Temperature)]);

    private static SensorReading Temperature(double value, int index) =>
        new($"/temperature/{index}", $"Sensor {index}", SensorKind.Temperature, value);
}
