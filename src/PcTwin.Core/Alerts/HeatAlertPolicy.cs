using PcTwin.Core.Diagnostics;
using PcTwin.Core.Diagnostics.Rules;

namespace PcTwin.Core.Alerts;

/// <summary>Decides when overheating deserves an alert: not for a short peak, and not again and again.</summary>
public sealed class HeatAlertPolicy
{
    private static readonly TimeSpan _minimumDuration = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan _toleratedPause = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan _silence = TimeSpan.FromMinutes(10);

    private readonly Dictionary<string, Episode> _episodes = [];

    /// <summary>To call with each analysis. Returns the findings to announce now.</summary>
    public IReadOnlyList<Finding> Update(IReadOnlyList<Finding> findings, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(findings);
        return [.. findings.Where(finding => finding.Code == HighTemperatureRule.Code && MustAlert(finding, now))];
    }

    private bool MustAlert(Finding finding, DateTimeOffset now)
    {
        if (!_episodes.TryGetValue(finding.ComponentId, out var episode))
        {
            episode = new Episode { HotSince = now, LastHotAt = now };
            _episodes.Add(finding.ComponentId, episode);
        }

        // It cooled down in between, or the PC was asleep.
        if (now - episode.LastHotAt > _toleratedPause)
        {
            episode.HotSince = now;
        }

        episode.LastHotAt = now;
        var isSilent = now - episode.LastAlertAt < _silence && finding.Severity <= episode.LastSeverity;
        if (now - episode.HotSince < _minimumDuration || isSilent)
        {
            return false;
        }

        episode.LastAlertAt = now;
        episode.LastSeverity = finding.Severity;
        return true;
    }

    private sealed class Episode
    {
        public DateTimeOffset HotSince { get; set; }

        public DateTimeOffset LastHotAt { get; set; }

        /// <summary>Null as long as nothing was announced.</summary>
        public DateTimeOffset? LastAlertAt { get; set; }

        public FindingSeverity LastSeverity { get; set; }
    }
}
