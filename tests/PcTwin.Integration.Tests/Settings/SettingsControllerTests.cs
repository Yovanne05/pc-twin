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
        var program = new FakeProgram(() =>
        {
            new SettingsFile(_data.Paths).Write(new ServiceSettings(IsHistoryEnabled: true));
            return SettingChange.Idle;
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
        var controller = CreateController(new FakeProgram(() => SettingChange.Cancelled));

        await controller.ApplyAsync(_turnOn, Ct);

        var state = controller.Read();
        Assert.Equal(SettingChange.Cancelled, state.Change);
        Assert.False(state.History.IsEnabled);
    }

    [Fact]
    public async Task ApplyAsync_AskedDuringAnotherChange_IsIgnored()
    {
        var program = new FakeProgram(() => SettingChange.Idle) { Gate = new TaskCompletionSource() };
        var controller = CreateController(program);
        var running = controller.ApplyAsync(_turnOn, Ct);
        await controller.ApplyAsync(_turnOn, Ct);
        program.Gate.SetResult();
        await running;

        Assert.Equal(1, program.CallCount);
    }

    private SettingsController CreateController(IServiceProgram program) =>
        new(new SettingsFile(_data.Paths), new HistoryReader(_data.Paths), program);

    private sealed class FakeProgram(Func<SettingChange> apply) : IServiceProgram
    {
        public bool IsAvailable => true;

        public int CallCount { get; private set; }

        public TaskCompletionSource? Gate { get; init; }

        public async Task<SettingChange> ApplyAsync(SetSettingCommand command, CancellationToken ct)
        {
            CallCount++;
            if (Gate is not null)
            {
                await Gate.Task;
            }

            return apply();
        }
    }
}
