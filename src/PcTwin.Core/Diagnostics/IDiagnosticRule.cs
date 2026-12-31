using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics;

/// <summary>One check. To add an analysis: write a rule, test it, add it to <see cref="DiagnosticEngine.CreateDefault"/>.</summary>
public interface IDiagnosticRule
{
    IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts);
}
