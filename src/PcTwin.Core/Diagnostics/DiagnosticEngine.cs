using PcTwin.Core.Diagnostics.Rules;
using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics;

public sealed class DiagnosticEngine(IReadOnlyList<IDiagnosticRule> rules)
{
    public static DiagnosticEngine CreateDefault() => new(
    [
        new HighTemperatureRule(),
        new StorageSpaceRule(),
        new DriveWearRule(),
        new IncidentRule(),
        new GraphicsSlowdownRule(),
        new PowerSupplyRule(),
        new ThermalDriftRule(),
        new RefreshRateRule(),
        new MemorySpeedRule(),
        new ResizableBarRule(),
        new GraphicsLinkRule(),
        new PowerPlanRule(),
    ]);

    /// <summary>Runs every rule, most severe findings first.</summary>
    public IReadOnlyList<Finding> Analyze(HardwareSnapshot snapshot, DiagnosticFacts facts) =>
    [
        .. rules
            .SelectMany(rule => rule.Evaluate(snapshot, facts))
            .OrderByDescending(finding => finding.Severity),
    ];
}
