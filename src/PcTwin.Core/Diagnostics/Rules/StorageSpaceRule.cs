using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags a drive that is almost full: an SSD slows down and Windows can no longer update.</summary>
public sealed class StorageSpaceRule : IDiagnosticRule
{
    public const string Code = "STORAGE_ALMOST_FULL";

    private const double Warning = 90;
    private const double Critical = 95;

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return from component in snapshot.Components
               where component.Kind == ComponentKind.Storage
               from sensor in component.Sensors
               where sensor.Kind == SensorKind.Load && sensor.Name == MainSensors.UsedSpace && sensor.Value >= Warning
               select sensor.Value >= Critical
                   ? new Finding(Code, FindingSeverity.Critical, component.Id, sensor.Value, Critical)
                   : new Finding(Code, FindingSeverity.Warning, component.Id, sensor.Value, Warning);
    }
}
