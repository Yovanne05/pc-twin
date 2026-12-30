
namespace PcTwin.Service.History;

internal sealed record HistoryRecorderOptions
{
    public TimeSpan Interval { get; init; } = TimeSpan.FromSeconds(5);

    public TimeSpan Retention { get; init; } = TimeSpan.FromDays(365);

    /// <summary>Creates the data folder with the right access. Does nothing in tests, which are not administrator.</summary>
    public required Action PrepareFolder { get; init; }
}
