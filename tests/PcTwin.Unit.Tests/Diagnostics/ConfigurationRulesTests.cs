using PcTwin.Core.Configuration;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Diagnostics.Rules;
using PcTwin.Core.Hardware;

namespace PcTwin.Unit.Tests.Diagnostics;

public class ConfigurationRulesTests
{
    private const long Megabyte = 1024 * 1024;

    private static readonly HardwareSnapshot _pc = Snapshots.Of(
        new HardwareComponent("/gpu", "NVIDIA GeForce RTX 5070", ComponentKind.Gpu, []),
        new HardwareComponent("/memory", "Total Memory", ComponentKind.Memory, []));

    [Theory]
    [InlineData(60, 240, true)]
    [InlineData(120, 144, true)]
    [InlineData(144, 150, false)]
    [InlineData(59, 60, false)]
    [InlineData(240, 240, false)]
    public void RefreshRate_OnlyAClearGap_IsReported(int current, int highest, bool isReported)
    {
        var findings = new RefreshRateRule().Evaluate(_pc, With(displays: [new(current, highest)]));

        Finding[] expected = isReported
            ? [new Finding(RefreshRateRule.Code, FindingSeverity.Info, "/gpu", current, highest)]
            : [];
        Assert.Equal(expected, findings);
    }

    [Fact]
    public void RefreshRate_SeveralSlowScreens_ReportsTheWorst()
    {
        var findings = new RefreshRateRule().Evaluate(_pc, With(displays: [new(60, 75), new(60, 240), new(60, 60)]));

        Assert.Equal(240, Assert.Single(findings).Threshold);
    }

    [Fact]
    public void MemorySpeed_XmpOff_IsReported()
    {
        var module = new MemoryModule("CMK16GX4M2B3200C16", 2133, 2133);

        var findings = new MemorySpeedRule().Evaluate(_pc, With(modules: [module, module]));

        Assert.Equal(new Finding(MemorySpeedRule.Code, FindingSeverity.Info, "/memory", 2133, 3200), Assert.Single(findings));
    }

    [Fact]
    public void MemorySpeed_MixedSticksAtTheSpeedOfTheSlowest_IsFine() => Assert.Empty(
        new MemorySpeedRule().Evaluate(_pc, With(modules:
        [
            new MemoryModule("F4-3600C18-8GVK", 3000, 3000),
            new MemoryModule("CMK16GX4M2B3000C15", 3000, 3000),
        ])));

    [Fact]
    public void MemorySpeed_UnknownSpeed_IsNotAProblem() => Assert.Empty(
        new MemorySpeedRule().Evaluate(_pc, With(modules: [new MemoryModule("CMK16GX4M2B3200C16", 0, 0)])));

    [Theory]
    [InlineData("NVIDIA GeForce RTX 5070", 256, true)]
    [InlineData("NVIDIA GeForce RTX 5070", 16_384, false)]
    [InlineData("NVIDIA GeForce GTX 1080", 256, false)]
    [InlineData("NVIDIA RTX 4000 Ada", 256, false)]
    public void ResizableBar_OnlyACardThatHasIt_IsReported(string card, long megabytes, bool isReported)
    {
        var pc = Snapshots.Of(new HardwareComponent("/gpu", card, ComponentKind.Gpu, []));

        var findings = new ResizableBarRule().Evaluate(pc, With(cards: [new(card, megabytes * Megabyte, 16, 16, GraphicsSlowdown.None)]));

        Assert.Equal(isReported ? 1 : 0, findings.Count());
    }

    [Theory]
    [InlineData(8, 16, true)]
    [InlineData(16, 16, false)]
    [InlineData(0, 0, false)]
    public void GraphicsLink_FewerLanesThanPossible_IsReported(int width, int highest, bool isReported)
    {
        var card = new GraphicsCard("NVIDIA GeForce RTX 5070", 0, width, highest, GraphicsSlowdown.None);

        Assert.Equal(isReported ? 1 : 0, new GraphicsLinkRule().Evaluate(_pc, With(cards: [card])).Count());
    }

    [Theory]
    [InlineData(GraphicsSlowdown.Heat, GraphicsSlowdownRule.HeatCode)]
    [InlineData(GraphicsSlowdown.PowerSupply, GraphicsSlowdownRule.PowerCode)]
    [InlineData(GraphicsSlowdown.PowerLimit, null)]
    public void GraphicsSlowdown_OnlyAnAbnormalReason_IsReported(GraphicsSlowdown slowdown, string? code)
    {
        var card = new GraphicsCard("NVIDIA GeForce RTX 5070", 0, 16, 16, slowdown);

        Assert.Equal(code, new GraphicsSlowdownRule().Evaluate(_pc, With(cards: [card])).SingleOrDefault()?.Code);
    }

    [Fact]
    public void PowerPlan_PowerSaver_IsReported()
    {
        var pc = Snapshots.Of(Snapshots.Component(ComponentKind.Cpu, 50));
        var facts = new DiagnosticFacts { Configuration = new SystemConfiguration { IsPowerSaverActive = true } };

        Assert.Equal(PowerPlanRule.Code, Assert.Single(new PowerPlanRule().Evaluate(pc, facts)).Code);
    }

    [Fact]
    public void Analyze_NothingKnown_ReportsNothing() =>
        Assert.Empty(DiagnosticEngine.CreateDefault().Analyze(_pc, DiagnosticFacts.None));

    private static DiagnosticFacts With(
        DisplayRefreshRate[]? displays = null, MemoryModule[]? modules = null, GraphicsCard[]? cards = null) =>
        new()
        {
            Configuration = new SystemConfiguration
            {
                Displays = displays ?? [],
                MemoryModules = modules ?? [],
                GraphicsCards = cards ?? [],
            },
        };
}
