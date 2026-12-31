using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using PcTwin.Core.Health;

namespace PcTwin.App.Health;

/// <summary>Finds the crashes in the System log, which any user can read. Only the date and the kind are kept.</summary>
internal sealed class WindowsEventLog : IIncidentReader
{
    private const int MaxEvents = 200;

    // Level 2 is an error: the corrected errors of level 3 are harmless and very common.
    private static readonly (string Filter, IncidentKind Kind)[] _sources =
    [
        ("Provider[@Name='Microsoft-Windows-Kernel-Power'] and EventID=41", IncidentKind.UnexpectedShutdown),
        ("Provider[@Name='Microsoft-Windows-WER-SystemErrorReporting'] and EventID=1001", IncidentKind.BlueScreen),
        ("Provider[@Name='Microsoft-Windows-WHEA-Logger'] and (Level=1 or Level=2)", IncidentKind.HardwareError),
        ("Provider[@Name='Display'] and EventID=4101", IncidentKind.DisplayDriverReset),
        ("Provider[@Name='disk'] and EventID=7", IncidentKind.DiskError),
    ];

    public IReadOnlyList<Incident> Read(DateTimeOffset since) =>
        IncidentLog.Clean(_sources.SelectMany(source => Read(source.Filter, source.Kind, since)));

    private static List<Incident> Read(string filter, IncidentKind kind, DateTimeOffset since)
    {
        var incidents = new List<Incident>();
        var start = since.UtcDateTime.ToString("O", CultureInfo.InvariantCulture);
        var query = new EventLogQuery(
            "System", PathType.LogName, $"*[System[{filter} and TimeCreated[@SystemTime>='{start}']]]")
        {
            ReverseDirection = true,
        };
        try
        {
            using var reader = new EventLogReader(query);
            while (incidents.Count < MaxEvents && reader.ReadEvent() is { } entry)
            {
                using (entry)
                {
                    if (entry.TimeCreated is { } date)
                    {
                        incidents.Add(new Incident(new DateTimeOffset(date).ToUniversalTime(), kind));
                    }
                }
            }
        }
        catch (Exception exception) when (exception is EventLogException or UnauthorizedAccessException)
        {
            // Log emptied or closed to the users of this PC: nothing to report.
        }

        return incidents;
    }
}
