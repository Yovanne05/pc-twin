using PcTwin.App.Elevation;
using PcTwin.App.Settings;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;
using PcTwin.Integration.Tests.Support;

namespace PcTwin.Integration.Tests.Settings;

public sealed class SettingsControllerTests : IDisposable
{
    private static readonly SetSettingCommand _turnOn = new(ServiceSetting.History, IsEnabled: true);

    private readonly TemporaryData _data = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose() => _data.Dispose();

    [Fact]
    public async Task ApplyAsync_UserAccepts_ShowsTheNewValue()
    {
        var program = new FakeServiceProgram(() =>
        {
            new SettingsFile(_data.Paths).Write(new ServiceSettings(IsHistoryEnabled: true));
            return ProgramResult.Done;
        });
        var controller = CreateController(program);
        var changes = new List<SettingChange>();
        controller.Changed += (_, _) => changes.Add(controller.Read().Change);

        await controller.ApplyAsync(_turnOn, Ct);

        Assert.Equal([SettingChange.Pending, SettingChange.Idle], changes);
        Assert.True(controller.Read().History.IsEnabled);
    }

    [Fact]
    public async Task ApplyAsync_UserRefuses_KeepsTheOldValue()
    {
        var controller = CreateController(new FakeServiceProgram(() => ProgramResult.Cancelled));

        await controller.ApplyAsync(_turnOn, Ct);

        var state = controller.Read();
        Assert.Equal(SettingChange.Cancelled, state.Change);
        Assert.False(state.History.IsEnabled);
    }

    [Fact]
    public async Task ApplyAsync_AskedDuringAnotherChange_IsIgnored()
    {
        var program = new FakeServiceProgram(() => ProgramResult.Done) { Gate = new TaskCompletionSource() };
        var controller = CreateController(program);
        var running = controller.ApplyAsync(_turnOn, Ct);
        await controller.ApplyAsync(_turnOn, Ct);
        program.Gate.SetResult();
        await running;

        Assert.Equal(1, program.CallCount);
    }

    [Fact]
    public void SetHeatAlert_TurnedOff_IsRememberedWithoutTheWindowsPrompt()
    {
        var program = new FakeServiceProgram(() => ProgramResult.Done);
        var controller = CreateController(program);
        Assert.True(controller.Read().IsHeatAlertEnabled);

        controller.SetHeatAlert(false);

        Assert.False(CreateController(program).Read().IsHeatAlertEnabled);
        Assert.Equal(0, program.CallCount);
    }

    [Fact]
    public void SetHeatAlert_FolderUnavailable_IsReported()
    {
        // A file where the preferences expect a folder.
        var blocked = Path.Combine(_data.Paths.Folder, "blocked");
        File.WriteAllText(blocked, "");
        var controller = new SettingsController(
            new SettingsFile(_data.Paths),
            new PreferencesFile(blocked),
            new HistoryReader(_data.Paths),
            new FakeServiceProgram(() => ProgramResult.Done));

        controller.SetHeatAlert(false);

        Assert.Equal(SettingChange.Failed, controller.Read().Change);
    }

    private SettingsController CreateController(IServiceProgram program) =>
        new(
            new SettingsFile(_data.Paths),
            new PreferencesFile(_data.Paths.Folder),
            new HistoryReader(_data.Paths),
            program);
}
