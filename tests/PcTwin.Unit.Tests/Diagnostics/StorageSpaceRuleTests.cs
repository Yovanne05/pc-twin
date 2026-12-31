using PcTwin.Core.Diagnostics;
using PcTwin.Core.Diagnostics.Rules;
using PcTwin.Core.Hardware;

namespace PcTwin.Unit.Tests.Diagnostics;

public class StorageSpaceRuleTests
{
    [Theory]
    [InlineData(90, FindingSeverity.Warning)]
    [InlineData(95, FindingSeverity.Critical)]
    public void Evaluate_AlmostFull_ReportsSeverity(double used, FindingSeverity severity) =>
        Assert.Equal(severity, Assert.Single(Evaluate("Used Space", used)).Severity);

    [Theory]
    [InlineData("Used Space", 89.9)]
    [InlineData("Total Activity", 100)]
    public void Evaluate_FreeSpaceOrBusyDrive_ReportsNothing(string sensor, double value) =>
        Assert.Empty(Evaluate(sensor, value));

    private static IEnumerable<Finding> Evaluate(string sensor, double value) => new StorageSpaceRule().Evaluate(
        Snapshots.Of(new HardwareComponent(
            "/nvme/0", "SSD", ComponentKind.Storage, [new SensorReading("/nvme/0/load/0", sensor, SensorKind.Load, value)])),
        DiagnosticFacts.None);
}
