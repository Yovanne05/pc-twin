using PcTwin.App.Configuration;
using PcTwin.Core.Diagnostics;
using PcTwin.Infrastructure.History;

namespace PcTwin.App.Diagnostics;

/// <summary>Keeps up to date what the analysis needs besides the live measures.</summary>
internal sealed class DiagnosticFactsFeed(
    ISystemConfigurationReader configuration, HistoryReader history, TimeProvider timeProvider)
{
    // A screen setting can change at any time; the trend of several weeks cannot.
    private static readonly TimeSpan _refresh = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan _driftRefresh = TimeSpan.FromHours(6);

    private DateTimeOffset _nextDrift;

    public DiagnosticFacts Current { get; private set; } = DiagnosticFacts.None;

    public async Task RunAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(_refresh);
        do
        {
            await RefreshAsync(ct);
        }
        while (await timer.WaitForNextTickAsync(ct));
    }

    public async Task RefreshAsync(CancellationToken ct)
    {
        var known = await Task.Run(configuration.Read, ct);
        Current = Current with { Configuration = known };

        var now = timeProvider.GetUtcNow();
        if (now >= _nextDrift)
        {
            _nextDrift = now + _driftRefresh;
            var drifts = await Task.Run(() => history.ReadThermalDrifts(now), ct);
            Current = Current with { Drifts = drifts };
        }
    }
}
