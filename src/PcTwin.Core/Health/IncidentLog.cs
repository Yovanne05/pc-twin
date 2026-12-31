namespace PcTwin.Core.Health;

public static class IncidentLog
{
    private static readonly TimeSpan _sameEvent = TimeSpan.FromMinutes(10);

    /// <summary>Most recent first, each crash counted once.</summary>
    public static IReadOnlyList<Incident> Clean(IEnumerable<Incident> incidents)
    {
        var ordered = incidents.OrderByDescending(incident => incident.At).ToList();
        var blueScreens = ordered.Where(incident => incident.Kind == IncidentKind.BlueScreen).ToList();

        // Windows writes an unexpected shutdown after each blue screen: it is the same crash.
        return
        [
            .. ordered.Where(incident => incident.Kind != IncidentKind.UnexpectedShutdown
                || !blueScreens.Exists(crash => (crash.At - incident.At).Duration() < _sameEvent)),
        ];
    }
}
