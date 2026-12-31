using PcTwin.Core.Hardware;

namespace PcTwin.Infrastructure.Transport;

/// <summary>Bounds what the app accepts from the pipe. Shape and types are already checked by <see cref="WireJson"/>.</summary>
internal static class SnapshotValidator
{
    private const int MaxComponents = 64;
    private const int MaxSensorsPerComponent = 512;
    private const int MaxFrameRates = 64;
    private const int MaxTextLength = 256;

    public static void ThrowIfInvalid(HardwareSnapshot snapshot)
    {
        Require(
            snapshot.ProtocolVersion == HardwareSnapshot.CurrentProtocolVersion,
            $"Unsupported protocol version {snapshot.ProtocolVersion}.");
        Require(snapshot.Components.Count <= MaxComponents, "Too many components.");
        Require(snapshot.Frames.Count <= MaxFrameRates, "Too many frame rates.");
        Require(snapshot.Frames.All(IsValid), "Invalid frame rate.");

        foreach (var component in snapshot.Components)
        {
            // Nullable annotations are not enforced by the serializer on collection items.
            Require(component is not null, "A component is null.");
            Require(IsValidText(component!.Id) && IsValidText(component.Name), "Invalid component text.");
            Require(component.Sensors.Count <= MaxSensorsPerComponent, "Too many sensors.");
            Require(component.Sensors.All(IsValid), "Invalid sensor.");
        }
    }

    private static bool IsValid(FrameRate? frames) =>
        frames is { FramesPerSecond: > 0, SlowestMilliseconds: >= 0 }
        && double.IsFinite(frames.FramesPerSecond)
        && double.IsFinite(frames.SlowestMilliseconds);

    private static bool IsValid(SensorReading? sensor) =>
        sensor is not null && IsValidText(sensor.Id) && IsValidText(sensor.Name) && double.IsFinite(sensor.Value);

    private static bool IsValidText(string text) => text.Length is > 0 and <= MaxTextLength;

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidDataException(message);
        }
    }
}
