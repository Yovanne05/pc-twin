namespace PcTwin.Core.Games;

/// <summary>Games played on this PC, oldest first, and the last change to judge.</summary>
public sealed record GameLog(IReadOnlyList<GameSession> Sessions, PcChange? LastChange)
{
    private const int MaxSessions = 300;

    public static GameLog Empty { get; } = new([], null);

    public GameLog Add(GameSession session) => this with { Sessions = [.. Sessions.TakeLast(MaxSessions - 1), session] };
}
