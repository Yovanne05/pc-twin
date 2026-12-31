namespace PcTwin.Core.Games;

/// <summary>Summary of one game played, from start to end.</summary>
public sealed record GameSession(string Game, DateTimeOffset StartedAt, int Minutes)
{
    public GameLimit Limit { get; init; }

    /// <summary>Share of the time spent on this limit, 0 to 100.</summary>
    public int LimitPercent { get; init; }

    /// <summary>Null when the images were not counted.</summary>
    public double? FramesPerSecond { get; init; }

    /// <summary>Seconds with one image much slower than the others. Null when the images were not counted.</summary>
    public int? Stutters { get; init; }

    public int? CpuLoad { get; init; }

    public int? GpuLoad { get; init; }

    public int? HighestCpuCelsius { get; init; }

    public int? HighestGpuCelsius { get; init; }

    public int? HighestMemoryLoad { get; init; }

    public bool WasGpuSlowedByHeat { get; init; }

    /// <summary>Other programs that used the processor, heaviest first.</summary>
    public IReadOnlyList<ProgramLoad> BackgroundPrograms { get; init; } = [];
}
