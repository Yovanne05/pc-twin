using PcTwin.Core.Configuration;
using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags a graphics card that slows down for a reason that is not normal.</summary>
public sealed class GraphicsSlowdownRule : IDiagnosticRule
{
    public const string HeatCode = "GPU_SLOWED_BY_HEAT";
    public const string PowerCode = "GPU_SLOWED_BY_POWER_SUPPLY";

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        foreach (var card in facts.Configuration.GraphicsCards)
        {
            if (snapshot.Find(ComponentKind.Gpu, card.Name) is not { } component)
            {
                continue;
            }

            if (card.Slowdown.HasFlag(GraphicsSlowdown.Heat))
            {
                yield return new Finding(
                    HeatCode, FindingSeverity.Warning, component.Id, component.HottestCelsius() ?? 0, 0);
            }

            if (card.Slowdown.HasFlag(GraphicsSlowdown.PowerSupply))
            {
                yield return new Finding(PowerCode, FindingSeverity.Critical, component.Id, 0, 0);
            }
        }
    }
}
