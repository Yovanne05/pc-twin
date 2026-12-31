using PcTwin.App.Configuration;
using PcTwin.App.Health;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Health;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;

namespace PcTwin.App.Diagnostics;

/// <summary>Keeps up to date what the analysis needs besides the live measures.</summary>
internal sealed class DiagnosticFactsFeed(
    ISystemConfigurationReader configuration,
    IIncidentReader incidents,
    HistoryReader history,
    PreferencesFile preferences,
    TimeProvider timeProvider)
{
    // A setting can change at any time, a crash is rare, and a trend takes weeks.
    private static readonly TimeSpan _refresh = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan _incidentRefresh = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan _historyRefresh = TimeSpan.FromHours(6);
    private static readonly TimeSpan _memory = TimeSpan.FromDays(30);

    private DateTimeOffset _nextIncidents;
    private DateTimeOffset _nextHistory;

    public DiagnosticFacts Current { get; private set; } = DiagnosticFacts.None;

    /// <summary>Highest use of the whole PC in the last month. Null without history.</summary>
    public int? PeakWatts { get; private set; }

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
        if (now >= _nextIncidents)
        {
            _nextIncidents = now + _incidentRefresh;
            var recent = await Task.Run(() => incidents.Read(now - _memory), ct);
            Current = Current with { Incidents = recent };
        }

        if (now >= _nextHistory)
        {
            _nextHistory = now + _historyRefresh;
            var (drifts, watts) = await Task.Run(
                () => (history.ReadThermalDrifts(now), history.ReadPeakPower(now - _memory)), ct);
            PeakWatts = watts + PowerUse.OtherPartsWatts;
            Current = Current with { Drifts = drifts };
            UpdatePower();
        }
    }

    /// <summary>To call when the user gives another power supply.</summary>
    public void UpdatePower() => Current = Current with
    {
        Power = PeakWatts is { } peak && preferences.Read().PowerSupplyWatts is { } supply
            ? new PowerUse(peak, supply)
            : null,
    };
}
