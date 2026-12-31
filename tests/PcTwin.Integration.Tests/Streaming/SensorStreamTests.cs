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

    [Fact(Timeout = 30_000)]
    public async Task ReadAllAsync_ServiceRunning_ReceivesAnalyzedStates()
    {
        var ct = TestContext.Current.CancellationToken;
        using var worker = CreateWorker();
        await worker.StartAsync(ct);

        var state = await FirstAsync(ConnectionStatus.Connected, ct);

        Assert.Equal("Fake CPU", state.Snapshot?.Components[0].Name);
        Assert.Equal(FakeFrameMeter.Rate, Assert.Single(state.Snapshot!.Frames));
        Assert.Equal(FindingSeverity.Critical, Assert.Single(state.Findings).Severity);
        await worker.StopAsync(ct);
    }

    [Fact(Timeout = 30_000)]
    public async Task ReadAllAsync_AppRestarted_ConnectsAgain()
    {
        var ct = TestContext.Current.CancellationToken;
        using var worker = CreateWorker();
        await worker.StartAsync(ct);

        await FirstAsync(ConnectionStatus.Connected, ct);
        var second = await FirstAsync(ConnectionStatus.Connected, ct);

        Assert.NotNull(second.Snapshot);
        await worker.StopAsync(ct);
    }

    [Fact(Timeout = 30_000)]
    public async Task ReadAllAsync_ServiceStopped_ReportsDisconnected()
    {
        var ct = TestContext.Current.CancellationToken;
        var state = await FirstAsync(ConnectionStatus.Disconnected, ct);

        Assert.Null(state.Snapshot);
    }

    [Fact]
    public async Task Connect_ClientAsksToWrite_IsRefused()
    {
        var ct = TestContext.Current.CancellationToken;
        using var worker = CreateWorker();
        await worker.StartAsync(ct);
        await using var client = new NamedPipeClientStream(".", _pipeName, PipeDirection.Out);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => client.ConnectAsync(5_000, ct));
        await worker.StopAsync(ct);
    }

    [Fact]
    public void Create_NameAlreadyTaken_Fails()
    {
        using var first = SensorPipeFactory.Create(_pipeName);

        Assert.ThrowsAny<Exception>(() => SensorPipeFactory.Create(_pipeName).Dispose());
    }

    private SnapshotStreamWorker CreateWorker() => new(
        new FakeSensorReader(),
        new FakeFrameMeter(),
        new SnapshotStreamOptions { PipeName = _pipeName, Interval = TimeSpan.FromMilliseconds(50) },
        NullLogger<SnapshotStreamWorker>.Instance);

    private async Task<TwinState> FirstAsync(ConnectionStatus status, CancellationToken ct)
    {
        var feed = new TwinStateFeed(_pipeName, DiagnosticEngine.CreateDefault(), () => DiagnosticFacts.None);
        await foreach (var state in feed.ReadAllAsync(ct))
        {
            if (state.Status == status)
            {
                return state;
            }
        }

        throw new InvalidOperationException("The feed never ends.");
    }
}
