using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags a component that runs hotter than some weeks ago, at the same load: dust, or worn thermal paste.</summary>
public sealed class ThermalDriftRule : IDiagnosticRule
{
    public const string Code = "THERMAL_DRIFT";

    // A warmer room explains a few degrees.
    private const double Threshold = 8;

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return from drift in facts.Drifts
               where drift.Celsius >= Threshold
               let component = snapshot.Find(drift.ComponentKind, drift.ComponentName)
               where component is not null
               select new Finding(Code, FindingSeverity.Warning, component.Id, drift.Celsius, Threshold);
    }
}
