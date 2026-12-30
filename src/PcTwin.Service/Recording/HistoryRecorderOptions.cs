using PcTwin.Storage;

namespace PcTwin.Service.Recording;

internal sealed record HistoryRecorderOptions
{
    public DataPaths Paths { get; init; } = DataPaths.Default;

    public TimeSpan Interval { get; init; } = TimeSpan.FromSeconds(5);

    public TimeSpan Retention { get; init; } = TimeSpan.FromDays(365);

    /// <summary>Creates the folder with the right access. Replaced in tests, which are not administrator.</summary>
    public Action<DataPaths> PrepareFolder { get; init; } = Settings.DataFolderGuard.EnsureCreated;
}
