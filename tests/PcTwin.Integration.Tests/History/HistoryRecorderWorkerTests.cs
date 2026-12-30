using Microsoft.Extensions.Logging.Abstractions;
using PcTwin.Service.Recording;
using PcTwin.Storage.History;
using PcTwin.Storage.Settings;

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
        using var worker = CreateWorker(data, reader, _ => { });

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
        using var worker = CreateWorker(data, reader, _ =>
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
        TemporaryData data, StubSensorReader reader, Action<PcTwin.Storage.DataPaths> prepareFolder)
    {
        var options = new HistoryRecorderOptions
        {
            Paths = data.Paths,
            Interval = TimeSpan.FromMilliseconds(20),
            PrepareFolder = prepareFolder,
        };
        return new HistoryRecorderWorker(
            new HistoryRecorder(reader, options, TimeProvider.System),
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
