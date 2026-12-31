using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags a graphics card that uses fewer lanes than it could: wrong slot, or badly seated.</summary>
public sealed class GraphicsLinkRule : IDiagnosticRule
{
    public const string Code = "GPU_LINK_REDUCED";

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return from card in facts.Configuration.GraphicsCards
               where card.LinkWidth > 0 && card.LinkWidth < card.HighestLinkWidth
               let component = snapshot.Find(ComponentKind.Gpu, card.Name)
               where component is not null
               select new Finding(Code, FindingSeverity.Info, component.Id, card.LinkWidth, card.HighestLinkWidth);
    }
}
