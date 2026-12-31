namespace PcTwin.Core.Hardware;

public static class HardwareSnapshotExtensions
{
    public static HardwareComponent? Find(this HardwareSnapshot snapshot, ComponentKind kind, string? name = null)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.Components.FirstOrDefault(
            component => component.Kind == kind && (name is null || component.Name == name));
    }

    /// <summary>Hottest sensor, null when none is read.</summary>
    public static double? HottestCelsius(this HardwareComponent component)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component.Sensors
            .Where(sensor => sensor.Kind == SensorKind.Temperature && sensor.Value > 0)
            .Max(sensor => (double?)sensor.Value);
    }

    /// <summary>The load that sums up the component, null when it is not read.</summary>
    public static double? MainLoad(this HardwareComponent component)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component.Sensors
            .FirstOrDefault(sensor => sensor.Kind == SensorKind.Load && sensor.Name == MainSensors.LoadOf(component.Kind))
            ?.Value;
    }
}
