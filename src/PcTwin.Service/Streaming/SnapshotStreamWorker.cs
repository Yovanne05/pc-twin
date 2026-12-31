using System.IO.Pipes;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PcTwin.Infrastructure.Transport;
using PcTwin.Service.Games;
using PcTwin.Service.Sensors;

namespace PcTwin.Service.Streaming;

/// <summary>Sends a snapshot at a fixed interval while the app is connected; reads no sensor otherwise.</summary>
internal sealed partial class SnapshotStreamWorker(
    ISensorReader reader,
    IFrameMeter frames,
    SnapshotStreamOptions options,
    ILogger<SnapshotStreamWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // One pipe reused for every client: the name is never released while the service runs.
        await using var pipe = SensorPipeFactory.Create(options.PipeName);
        while (!stoppingToken.IsCancellationRequested)
        {
            await ServeNextClientAsync(pipe, stoppingToken);
        }
    }

    private async Task ServeNextClientAsync(NamedPipeServerStream pipe, CancellationToken ct)
    {
        try
        {
            await pipe.WaitForConnectionAsync(ct);
            LogClientConnected();
            await StreamAsync(pipe, ct);
        }
        catch (IOException)
        {
            LogClientLeft();
        }
        catch (TimeoutException)
        {
            LogClientStuck();
        }
        finally
        {
            frames.Stop();
            Release(pipe);
        }
    }

    private async Task StreamAsync(NamedPipeServerStream pipe, CancellationToken ct)
    {
        using var timer = new PeriodicTimer(options.Interval);
        do
        {
            var snapshot = reader.Read() with { Frames = frames.Read() };
            await SnapshotFraming.WriteAsync(pipe, snapshot, ct).WaitAsync(options.WriteTimeout, ct);
        }
        while (await timer.WaitForNextTickAsync(ct));
    }

    private static void Release(NamedPipeServerStream pipe)
    {
        try
        {
            pipe.Disconnect();
        }
        catch (InvalidOperationException)
        {
            // No client was connected: nothing to release.
        }
    }

    [LoggerMessage(LogLevel.Information, "App connected.")]
    private partial void LogClientConnected();

    [LoggerMessage(LogLevel.Information, "App disconnected.")]
    private partial void LogClientLeft();

    [LoggerMessage(LogLevel.Warning, "App dropped: it stopped reading.")]
    private partial void LogClientStuck();
}
