using PcTwin.App.Configuration;
using PcTwin.App.Diagnostics;
using PcTwin.Core.Configuration;
using PcTwin.Core.Diagnostics;
using PcTwin.Infrastructure.History;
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
    public async Task RefreshAsync_ScreenSettingChanged_IsSeen()
    {
        using var data = new TemporaryData();
        var pc = new FakeConfiguration();
        var feed = new DiagnosticFactsFeed(pc, new HistoryReader(data.Paths), TimeProvider.System);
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

        public SystemConfiguration Read() => new([new DisplayRefreshRate(Hertz, 240)], [], []);
    }
}
