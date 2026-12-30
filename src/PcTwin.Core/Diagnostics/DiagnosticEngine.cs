using PcTwin.Contracts.Hardware;
using PcTwin.Core.Diagnostics.Rules;

namespace PcTwin.Core.Diagnostics;

public sealed class DiagnosticEngine(IReadOnlyList<IDiagnosticRule> rules)
{
    public static DiagnosticEngine CreateDefault() => new([new HighTemperatureRule()]);

    /// <summary>Runs every rule, most severe findings first.</summary>
    public IReadOnlyList<Finding> Analyze(HardwareSnapshot snapshot) =>
        [.. rules.SelectMany(rule => rule.Evaluate(snapshot)).OrderByDescending(finding => finding.Severity)];
}
