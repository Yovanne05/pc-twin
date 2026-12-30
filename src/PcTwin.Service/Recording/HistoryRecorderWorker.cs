using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace PcTwin.Service.Recording;

/// <summary>Runs the recorder in the background. A failure never stops the live view.</summary>
internal sealed partial class HistoryRecorderWorker(
    HistoryRecorder recorder,
    HistoryRecorderOptions options,
    ILogger<HistoryRecorderWorker> logger) : BackgroundService
{
    private bool _isFailing;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Interval);
        try
        {
            do
            {
                Try(recorder.Tick);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // The PC is shutting down, or the service is being stopped.
        }

        Try(recorder.Stop);
    }

    private void Try(Action action)
    {
        try
        {
            action();
            _isFailing = false;
        }
#pragma warning disable CA1031 // A full disk or a faulty sensor must not take the whole service down.
        catch (Exception exception)
#pragma warning restore CA1031
        {
            // Tried again at each tick: only the first failure goes to the log.
            if (!_isFailing)
            {
                LogFailure(exception);
            }

            _isFailing = true;
        }
    }

    [LoggerMessage(LogLevel.Error, "The measures are not recorded.")]
    private partial void LogFailure(Exception exception);
}
