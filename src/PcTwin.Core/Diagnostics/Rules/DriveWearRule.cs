using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags a drive close to the end of its life.</summary>
public sealed class DriveWearRule : IDiagnosticRule
{
    public const string Code = "DRIVE_WORN_OUT";

    private const double Warning = 20;
    private const double Critical = 5;

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return from component in snapshot.Components
               where component.Kind == ComponentKind.Storage
               from sensor in component.Sensors
               where sensor.Kind == SensorKind.Life && sensor.Value <= Warning
               select sensor.Value <= Critical
                   ? new Finding(Code, FindingSeverity.Critical, component.Id, sensor.Value, Critical)
                   : new Finding(Code, FindingSeverity.Warning, component.Id, sensor.Value, Warning);
    }
}
