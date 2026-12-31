using PcTwin.Core.Diagnostics;
using PcTwin.Core.Diagnostics.Rules;
using PcTwin.Core.Hardware;
using PcTwin.Core.Health;

namespace PcTwin.Unit.Tests.Diagnostics;

public class HealthRulesTests
{
    private static readonly HardwareSnapshot _pc = Snapshots.Of(
        Snapshots.Component(ComponentKind.Cpu, 50),
        Snapshots.Component(ComponentKind.Gpu, 50),
        Snapshots.Component(ComponentKind.Motherboard, 50),
        Snapshots.Component(ComponentKind.Storage, 50));

    [Theory]
    [InlineData(100, null)]
    [InlineData(21, null)]
    [InlineData(20, FindingSeverity.Warning)]
    [InlineData(5, FindingSeverity.Critical)]
    [InlineData(0, FindingSeverity.Critical)]
    public void DriveWear_LifeLeft_SetsTheSeverity(double life, FindingSeverity? expected)
    {
        var pc = Snapshots.Of(new HardwareComponent(
            "/nvme/0", "SSD", ComponentKind.Storage, [new SensorReading("/nvme/0/level/20", "Life", SensorKind.Life, life)]));

        Assert.Equal(expected, new DriveWearRule().Evaluate(pc, DiagnosticFacts.None).SingleOrDefault()?.Severity);
    }

    [Theory]
    [InlineData(IncidentKind.HardwareError, 1, true)]
    [InlineData(IncidentKind.UnexpectedShutdown, 1, false)]
    [InlineData(IncidentKind.UnexpectedShutdown, 2, true)]
    [InlineData(IncidentKind.DisplayDriverReset, 1, false)]
    public void Incidents_EnoughInAWeek_AreReported(IncidentKind kind, int count, bool isReported)
    {
        var incidents = Enumerable.Range(1, count).Select(day => At(TimeSpan.FromDays(day), kind));

        Assert.Equal(isReported ? 1 : 0, Evaluate(incidents).Count());
    }

    [Fact]
    public void Incidents_OlderThanAWeek_AreForgotten() =>
        Assert.Empty(Evaluate([At(TimeSpan.FromDays(8), IncidentKind.DiskError)]));

    [Fact]
    public void Clean_BlueScreenThenShutdown_IsOneCrash()
    {
        var crash = At(TimeSpan.FromHours(5), IncidentKind.BlueScreen);
        var restart = At(TimeSpan.FromHours(5) - TimeSpan.FromMinutes(1), IncidentKind.UnexpectedShutdown);
        var other = At(TimeSpan.FromHours(2), IncidentKind.UnexpectedShutdown);

        Assert.Equal([other, crash], IncidentLog.Clean([crash, restart, other]));
    }

    [Theory]
    [InlineData(519, false)]
    [InlineData(520, true)]
    public void PowerSupply_LittleMargin_IsReported(int watts, bool isReported)
    {
        var facts = new DiagnosticFacts { Power = new PowerUse(watts, 650) };

        Assert.Equal(isReported ? 1 : 0, new PowerSupplyRule().Evaluate(_pc, facts).Count());
    }

    private static Incident At(TimeSpan age, IncidentKind kind) => new(Snapshots.CapturedAt - age, kind);

    private static IEnumerable<Finding> Evaluate(IEnumerable<Incident> incidents) =>
        new IncidentRule().Evaluate(_pc, new DiagnosticFacts { Incidents = [.. incidents] });
}
