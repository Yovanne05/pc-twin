using PcTwin.Contracts.Hardware;

namespace PcTwin.Storage.History;

/// <summary>Chooses what is worth keeping: a graphics card alone exposes dozens of sensors.</summary>
internal static class RecordedMeasures
{
    // The one load that sums up a component, by its LibreHardwareMonitor name.
    private static readonly Dictionary<ComponentKind, string> _mainLoads = new()
    {
        [ComponentKind.Cpu] = "CPU Total",
        [ComponentKind.Gpu] = "GPU Core",
        [ComponentKind.Memory] = "Memory",
        [ComponentKind.Storage] = "Used Space",
    };

    public static bool Includes(ComponentKind component, SensorReading sensor) => sensor.Kind switch
    {
        // Stuck at zero is what a missing driver looks like, not a measure.
        SensorKind.Temperature => sensor.Value > 0,
        SensorKind.Power => sensor.Value > 0 && sensor.Name.Contains("Package", StringComparison.Ordinal),
        SensorKind.Fan => true,
        SensorKind.Load => _mainLoads.GetValueOrDefault(component) == sensor.Name,
        _ => false,
    };
}
