using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags the power plan that slows the processor down.</summary>
public sealed class PowerPlanRule : IDiagnosticRule
{
    public const string Code = "POWER_SAVER_PLAN";

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        if (facts.Configuration.IsPowerSaverActive && snapshot.Find(ComponentKind.Cpu) is { } processor)
        {
            yield return new Finding(Code, FindingSeverity.Info, processor.Id, 0, 0);
        }
    }
}
