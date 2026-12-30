using PcTwin.Core.Settings;
using PcTwin.Infrastructure.Settings;
using PcTwin.Integration.Tests.Support;

namespace PcTwin.Integration.Tests.Settings;

public sealed class SettingsFileTests : IDisposable
{
    private readonly TemporaryData _data = new();

    public void Dispose() => _data.Dispose();

    [Fact]
    public void Read_NoFile_EverythingIsOff() =>
        Assert.Equal(new ServiceSettings(IsHistoryEnabled: false), new SettingsFile(_data.Paths).Read());

    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("""{"isHistoryEnabled":"yes"}""")]
    [InlineData("""{"isHistoryEnabled":true,"extra":1}""")]
    public void Read_DamagedFile_EverythingIsOff(string content)
    {
        File.WriteAllText(_data.Paths.Settings, content);

        Assert.False(new SettingsFile(_data.Paths).Read().IsHistoryEnabled);
    }

    [Fact]
    public async Task Write_FileBeingRead_WaitsThenReplacesIt()
    {
        var file = new SettingsFile(_data.Paths);
        file.Write(new ServiceSettings());
        var reading = new FileStream(
            _data.Paths.Settings, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

        var settings = file.Read().With(ServiceSetting.History, isEnabled: true);
        var writing = Task.Run(() => file.Write(settings), TestContext.Current.CancellationToken);
        await Task.Delay(120, TestContext.Current.CancellationToken);
        Assert.False(writing.IsCompleted);
        await reading.DisposeAsync();
        await writing;

        Assert.True(file.Read().IsHistoryEnabled);
    }
}
