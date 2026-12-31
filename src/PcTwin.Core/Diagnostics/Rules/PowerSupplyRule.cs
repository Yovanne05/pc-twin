using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags a power supply with little margin: short peaks go well above what the sensors see.</summary>
public sealed class PowerSupplyRule : IDiagnosticRule
{
    public const string Code = "POWER_SUPPLY_TIGHT";

    private const double AcceptedShare = 0.8;

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        if (facts.Power is { } power
            && power.PeakWatts >= power.SupplyWatts * AcceptedShare
            && snapshot.Find(ComponentKind.Motherboard) is { } motherboard)
        {
            yield return new Finding(
                Code, FindingSeverity.Warning, motherboard.Id, power.PeakWatts, power.SupplyWatts);
        }
    }
}
