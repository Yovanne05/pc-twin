using Microsoft.Extensions.Logging.Abstractions;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;
using PcTwin.Integration.Tests.Support;
using PcTwin.Service.History;

namespace PcTwin.Integration.Tests.History;

public class HistoryRecorderWorkerTests
{
    [Fact(Timeout = 30_000)]
    public async Task StopAsync_ServiceStopped_SavesTheMinuteInProgress()
    {
        var ct = TestContext.Current.CancellationToken;
        using var data = new TemporaryData();
        new SettingsFile(data.Paths).Write(new ServiceSettings(IsHistoryEnabled: true));
        var reader = new StubSensorReader(TimeProvider.System);
        using var worker = CreateWorker(data, reader, () => { });

        await worker.StartAsync(ct);
        await WaitUntilAsync(() => reader.ReadCount > 0, ct);
        await worker.StopAsync(ct);

        Assert.NotNull(new HistoryReader(data.Paths).ReadStatus().LastRecordedAt);
    }

    [Fact(Timeout = 30_000)]
    public async Task ExecuteAsync_FolderNotReady_KeepsTryingWithoutStoppingTheService()
    {
        var ct = TestContext.Current.CancellationToken;
        using var data = new TemporaryData();
        new SettingsFile(data.Paths).Write(new ServiceSettings(IsHistoryEnabled: true));
        var reader = new StubSensorReader(TimeProvider.System);
        var failures = 0;
        using var worker = CreateWorker(data, reader, () =>
        {
            if (failures++ < 2)
            {
                throw new UnauthorizedAccessException();
            }
        });

        await worker.StartAsync(ct);
        await WaitUntilAsync(() => reader.ReadCount > 0, ct);

        Assert.False(worker.ExecuteTask?.IsCompleted);
        await worker.StopAsync(ct);
    }

    private static HistoryRecorderWorker CreateWorker(
        TemporaryData data, StubSensorReader reader, Action prepareFolder)
    {
        var options = new HistoryRecorderOptions
        {
            Interval = TimeSpan.FromMilliseconds(20),
            PrepareFolder = prepareFolder,
        };
        return new HistoryRecorderWorker(
            new HistoryRecorder(
                reader, new SettingsFile(data.Paths), new HistoryWriter(data.Paths), options, TimeProvider.System),
            options,
            NullLogger<HistoryRecorderWorker>.Instance);
    }

    private static async Task WaitUntilAsync(Func<bool> condition, CancellationToken ct)
    {
        while (!condition())
        {
            await Task.Delay(10, ct);
        }
    }
}
