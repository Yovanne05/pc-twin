using Microsoft.Extensions.Logging.Abstractions;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.Settings;
using PcTwin.Integration.Tests.Support;
using PcTwin.Service.Games;

namespace PcTwin.Integration.Tests.Games;

public class EtwFrameMeterTests
{
    [Fact]
    public void Read_SettingOff_ListensToNothing()
    {
        using var data = new TemporaryData();
        using var meter = new EtwFrameMeter(new SettingsFile(data.Paths), NullLogger<EtwFrameMeter>.Instance);

        Assert.Empty(meter.Read());
    }

    /// <summary>No game on the CI: this proves that Windows accepts the session, and that it can be opened again.</summary>
    [Fact]
    public void Read_SettingOn_OpensAndClosesTheSession()
    {
        Assert.SkipUnless(Environment.IsPrivilegedProcess, "Needs administrator rights: runs on the CI.");
        using var data = new TemporaryData();
        var settings = new SettingsFile(data.Paths);
        settings.Write(new ServiceSettings(IsFrameRateEnabled: true));
        var log = new RecordingLogger<EtwFrameMeter>();
        using var meter = new EtwFrameMeter(settings, log);

        meter.Read();
        Assert.True(meter.IsListening);
        meter.Stop();

        Assert.False(meter.IsListening);
        Assert.Empty(log.Messages);
    }

    [Theory]
    [InlineData(42, 8, 0, true)]
    [InlineData(55, 8, 0, true)]
    [InlineData(42, 4, 0, true)]
    [InlineData(42, 8, 1, false)]
    [InlineData(43, 8, 0, false)]
    public void IsDxgiImage_TestOrOtherEvent_IsNotAnImage(int id, int pointerSize, byte flags, bool expected)
    {
        var data = new byte[pointerSize + 8];
        data[pointerSize] = flags;

        Assert.Equal(expected, PresentEvent.IsDxgiImage(id, data, pointerSize));
    }

    [Fact]
    public void IsDxgiImage_TruncatedEvent_IsIgnored() => Assert.False(PresentEvent.IsDxgiImage(42, new byte[6], 8));
}
