using PcTwin.Core.Diagnostics;
using PcTwin.Core.Diagnostics.Rules;
using PcTwin.Core.Hardware;

namespace PcTwin.Unit.Tests.Diagnostics;

public class HighTemperatureRuleTests
{
    private readonly HighTemperatureRule _rule = new();

    [Theory]
    [InlineData(85, FindingSeverity.Warning, 85)]
    [InlineData(94.9, FindingSeverity.Warning, 85)]
    [InlineData(95, FindingSeverity.Critical, 95)]
    public void Evaluate_CpuOverThreshold_ReportsSeverity(double value, FindingSeverity severity, double threshold)
    {
        var findings = _rule.Evaluate(Snapshots.Of(Snapshots.Component(ComponentKind.Cpu, value)), DiagnosticFacts.None);

        Assert.Equal(new Finding(HighTemperatureRule.Code, severity, "/Cpu/0", value, threshold), Assert.Single(findings));
    }

    [Fact]
    public void Evaluate_CpuBelowThreshold_ReportsNothing() =>
        Assert.Empty(_rule.Evaluate(Snapshots.Of(Snapshots.Component(ComponentKind.Cpu, 84.9)), DiagnosticFacts.None));

    [Fact]
    public void Evaluate_SeveralSensors_UsesTheHottest()
    {
        var findings = _rule.Evaluate(Snapshots.Of(Snapshots.Component(ComponentKind.Gpu, 40, 91, 60)), DiagnosticFacts.None);

        Assert.Equal(91, Assert.Single(findings).MeasuredValue);
    }

    [Fact]
    public void Evaluate_MotherboardProbe_IsIgnored() =>
        Assert.Empty(_rule.Evaluate(Snapshots.Of(Snapshots.Component(ComponentKind.Motherboard, 127)), DiagnosticFacts.None));

    [Fact]
    public void Evaluate_NoTemperature_ReportsNothing() =>
        Assert.Empty(_rule.Evaluate(Snapshots.Of(Snapshots.Component(ComponentKind.Cpu)), DiagnosticFacts.None));

    [Fact]
    public void Analyze_MixedSeverities_PutsCriticalFirst()
    {
        var snapshot = Snapshots.Of(
            Snapshots.Component(ComponentKind.Cpu, 86),
            Snapshots.Component(ComponentKind.Gpu, 95));

        var findings = DiagnosticEngine.CreateDefault().Analyze(snapshot, DiagnosticFacts.None);

        Assert.Equal([FindingSeverity.Critical, FindingSeverity.Warning], findings.Select(finding => finding.Severity));
    }
}
