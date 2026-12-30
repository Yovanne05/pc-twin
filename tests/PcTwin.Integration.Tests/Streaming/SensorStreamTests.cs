using System.IO.Pipes;
using Microsoft.Extensions.Logging.Abstractions;
using PcTwin.App.Twin;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Twin;
using PcTwin.Integration.Tests.Support;
using PcTwin.Service.Streaming;

namespace PcTwin.Integration.Tests.Streaming;

/// <summary>Service and app talking over a real Windows pipe; only the sensors are fake.</summary>
public class SensorStreamTests
{
    private readonly string _pipeName = $"PcTwin.Tests.{Guid.NewGuid():N}";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact(Timeout = 30_000)]
    public async Task ReadAllAsync_ServiceRunning_ReceivesAnalyzedStates()
    {
        using var worker = CreateWorker();
        await worker.StartAsync(Ct);

        var state = await FirstAsync(ConnectionStatus.Connected);

        Assert.Equal("Fake CPU", state.Snapshot?.Components[0].Name);
        Assert.Equal(FindingSeverity.Critical, Assert.Single(state.Findings).Severity);
        await worker.StopAsync(Ct);
    }

    [Fact(Timeout = 30_000)]
    public async Task ReadAllAsync_AppRestarted_ConnectsAgain()
    {
        using var worker = CreateWorker();
        await worker.StartAsync(Ct);

        await FirstAsync(ConnectionStatus.Connected);
        var second = await FirstAsync(ConnectionStatus.Connected);

        Assert.NotNull(second.Snapshot);
        await worker.StopAsync(Ct);
    }

    [Fact(Timeout = 30_000)]
    public async Task ReadAllAsync_ServiceStopped_ReportsDisconnected()
    {
        var state = await FirstAsync(ConnectionStatus.Disconnected);

        Assert.Null(state.Snapshot);
    }

    [Fact]
    public async Task Connect_ClientAsksToWrite_IsRefused()
    {
        using var worker = CreateWorker();
        await worker.StartAsync(Ct);
        await using var client = new NamedPipeClientStream(".", _pipeName, PipeDirection.Out);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => client.ConnectAsync(5_000, Ct));
        await worker.StopAsync(Ct);
    }

    [Fact]
    public void Create_NameAlreadyTaken_Fails()
    {
        using var first = SensorPipeFactory.Create(_pipeName);

        Assert.ThrowsAny<Exception>(() => SensorPipeFactory.Create(_pipeName).Dispose());
    }

    private SnapshotStreamWorker CreateWorker() => new(
        new FakeSensorReader(),
        new SnapshotStreamOptions { PipeName = _pipeName, Interval = TimeSpan.FromMilliseconds(50) },
        NullLogger<SnapshotStreamWorker>.Instance);

    private async Task<TwinState> FirstAsync(ConnectionStatus status)
    {
        var feed = new TwinStateFeed(_pipeName, DiagnosticEngine.CreateDefault());
        await foreach (var state in feed.ReadAllAsync(Ct))
        {
            if (state.Status == status)
            {
                return state;
            }
        }

        throw new InvalidOperationException("The feed never ends.");
    }
}
