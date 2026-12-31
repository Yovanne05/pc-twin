namespace PcTwin.Core.History;

/// <summary>Period to draw, cut in steps so that a curve never has more than a few hundred points.</summary>
public sealed record HistoryWindow(DateTimeOffset From, DateTimeOffset To, TimeSpan Step)
{
    public static HistoryWindow Ending(DateTimeOffset now, HistoryRange range)
    {
        var (duration, step) = range switch
        {
            HistoryRange.Hour => (TimeSpan.FromHours(1), TimeSpan.FromMinutes(1)),
            HistoryRange.Day => (TimeSpan.FromDays(1), TimeSpan.FromMinutes(10)),
            HistoryRange.Month => (TimeSpan.FromDays(30), TimeSpan.FromHours(2)),
            _ => throw new ArgumentOutOfRangeException(nameof(range), range, "Unknown range."),
        };

        // Starts on a step: the same minutes always fall in the same point.
        var stepSeconds = (long)step.TotalSeconds;
        var from = (now - duration).ToUnixTimeSeconds() / stepSeconds * stepSeconds;
        return new HistoryWindow(DateTimeOffset.FromUnixTimeSeconds(from), now, step);
    }
}
