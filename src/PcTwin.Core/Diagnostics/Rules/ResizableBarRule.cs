using System.Text.RegularExpressions;
using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags a recent NVIDIA card whose memory is only opened to the processor by small parts.</summary>
public sealed partial class ResizableBarRule : IDiagnosticRule
{
    public const string Code = "RESIZABLE_BAR_OFF";

    // Size without Resizable BAR; with it, the whole memory of the card.
    private const long ClosedBytes = 256L * 1024 * 1024;
    private const double BytesPerMegabyte = 1024 * 1024;

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return from aperture in facts.Configuration.GraphicsApertures
               where aperture.Bytes is > 0 and <= ClosedBytes && SupportedCard().IsMatch(aperture.CardName)
               let card = snapshot.Find(ComponentKind.Gpu, aperture.CardName)
               where card is not null
               select new Finding(
                   Code, FindingSeverity.Info, card.Id, aperture.Bytes / BytesPerMegabyte, ClosedBytes / BytesPerMegabyte);
    }

    // Older cards do not have it: the advice would be impossible to follow.
    [GeneratedRegex(@"GeForce RTX [345]0\d0", RegexOptions.CultureInvariant)]
    private static partial Regex SupportedCard();
}
