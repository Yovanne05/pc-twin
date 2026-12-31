using PcTwin.App.Configuration;
using PcTwin.App.Diagnostics;
using PcTwin.Core.Configuration;
using PcTwin.Core.Diagnostics;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;
using PcTwin.Integration.Tests.Support;

namespace PcTwin.Integration.Tests.Configuration;

public class WindowsConfigurationTests
{
    /// <summary>The CI machine has no real screen or graphics card: this proves that Windows accepts the questions.</summary>
    [Fact]
    public void Read_AnyPc_AnswersWithPlausibleValues()
    {
        var configuration = new WindowsConfigurationReader().Read();

        Assert.All(configuration.Displays, display => Assert.InRange(display.CurrentHertz, 2, display.HighestHertz));
        Assert.All(configuration.MemoryModules, module => Assert.InRange(module.ConfiguredSpeed, 0, 20_000));
    }

    [Fact]
    public void SetHertz_UnknownScreen_IsRefused() =>
        Assert.False(Displays.SetHertz(@"\\.\NO_SUCH_SCREEN", 60, isSaved: false));

    [Fact]
    public void PowerPlan_ActivatedAgain_IsTheSame()
    {
        var plan = PowerPlans.ReadActive();

        Assert.NotNull(plan);
        Assert.True(PowerPlans.Activate(plan.Value));
        Assert.Equal(plan, PowerPlans.ReadActive());
    }

    [Theory]
    [InlineData(0x01, GraphicsSlowdown.None)]
    [InlineData(0x04, GraphicsSlowdown.PowerLimit)]
    [InlineData(0x20, GraphicsSlowdown.Heat)]
    [InlineData(0x40 | 0x80, GraphicsSlowdown.Heat | GraphicsSlowdown.PowerSupply)]
    public void ToSlowdown_ReasonsOfTheDriver_KeepsTheUsefulOnes(ulong reasons, GraphicsSlowdown expected) =>
        Assert.Equal(expected, NvidiaDriver.ToSlowdown(reasons));

    [Fact]
    public async Task RefreshAsync_ScreenSettingChanged_IsSeen()
    {
        using var data = new TemporaryData();
        var pc = new FakeConfiguration();
        var feed = new DiagnosticFactsFeed(
            pc,
            new FakeIncidents(),
            new HistoryReader(data.Paths),
            new PreferencesFile(data.Paths.Folder),
            TimeProvider.System);
        Assert.Equal(DiagnosticFacts.None, feed.Current);

        await feed.RefreshAsync(TestContext.Current.CancellationToken);
        Assert.Equal(60, feed.Current.Configuration.Displays[0].CurrentHertz);

        pc.Hertz = 240;
        await feed.RefreshAsync(TestContext.Current.CancellationToken);
        Assert.Equal(240, feed.Current.Configuration.Displays[0].CurrentHertz);
    }

    private sealed class FakeConfiguration : ISystemConfigurationReader
    {
        public int Hertz { get; set; } = 60;

        public SystemConfiguration Read() => new() { Displays = [new DisplayRefreshRate(Hertz, 240)] };
    }
}
