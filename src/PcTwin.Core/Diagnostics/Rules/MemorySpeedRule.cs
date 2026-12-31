using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags memory running below the speed it was sold for: XMP or EXPO is off in the BIOS.</summary>
public sealed class MemorySpeedRule : IDiagnosticRule
{
    public const string Code = "LOW_MEMORY_SPEED";

    // Boards round the speed: 3192 for 3200.
    private const double AcceptedShare = 0.95;

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var modules = facts.Configuration.MemoryModules.Where(module => module.ConfiguredSpeed > 0).ToList();
        if (modules.Count == 0 || snapshot.Find(ComponentKind.Memory) is not { } memory)
        {
            yield break;
        }

        // All sticks run together, so the slowest one sets the limit.
        var configured = modules.Min(module => module.ConfiguredSpeed);
        var rated = modules.Min(module => module.RatedSpeed);
        if (configured < rated * AcceptedShare)
        {
            yield return new Finding(Code, FindingSeverity.Info, memory.Id, configured, rated);
        }
    }
}
