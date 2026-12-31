using PcTwin.Core.Hardware;

namespace PcTwin.Core.History;

/// <summary>Chooses what is worth keeping: a graphics card alone exposes dozens of sensors.</summary>
internal static class RecordedMeasures
{
    public static bool Includes(ComponentKind component, SensorReading sensor) => sensor.Kind switch
    {
        // Stuck at zero is what a missing driver looks like, not a measure.
        SensorKind.Temperature => sensor.Value > 0,
        SensorKind.Power => sensor.Value > 0 && sensor.Name.Contains("Package", StringComparison.Ordinal),
        SensorKind.Fan => true,
        SensorKind.Load => MainSensors.LoadOf(component) == sensor.Name,
        _ => false,
    };
}
