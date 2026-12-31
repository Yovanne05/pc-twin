using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags a screen running well below its best refresh rate. Attached to the graphics card, which drives it.</summary>
public sealed class RefreshRateRule : IDiagnosticRule
{
    public const string Code = "LOW_REFRESH_RATE";

    // 144 instead of 150 Hz is a choice; 60 instead of 240 is an oversight.
    private const double AcceptedShare = 0.9;

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);

        // One finding is enough: the next screen shows up once this one is fixed.
        var slowest = facts.Configuration.Displays
            .Where(display => display.CurrentHertz < display.HighestHertz * AcceptedShare)
            .MinBy(display => (double)display.CurrentHertz / display.HighestHertz);
        if (slowest is not null && snapshot.Find(ComponentKind.Gpu) is { } card)
        {
            yield return new Finding(Code, FindingSeverity.Info, card.Id, slowest.CurrentHertz, slowest.HighestHertz);
        }
    }
}
