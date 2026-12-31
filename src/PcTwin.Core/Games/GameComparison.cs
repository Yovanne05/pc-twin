namespace PcTwin.Core.Games;

/// <summary>Same game before and after a change.</summary>
public sealed record GameComparison(string Game, GameFigures Before, GameFigures After)
{
    private const int MaxSessions = 5;

    public static IReadOnlyList<GameComparison> Of(GameLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        if (log.LastChange is not { } change)
        {
            return [];
        }

        return
        [
            .. from session in log.Sessions
               group session by session.Game into game
               let before = game.Where(session => session.StartedAt < change.At).TakeLast(MaxSessions).ToList()
               let after = game.Where(session => session.StartedAt >= change.At).TakeLast(MaxSessions).ToList()
               where before.Count > 0 && after.Count > 0
               select new GameComparison(game.Key, GameFigures.Average(before), GameFigures.Average(after)),
        ];
    }
}

/// <summary>Averages of several sessions of a game.</summary>
public sealed record GameFigures(int SessionCount, int? FramesPerSecond, int? CpuCelsius, int? GpuCelsius)
{
    internal static GameFigures Average(IReadOnlyCollection<GameSession> sessions) => new(
        sessions.Count,
        Round(sessions.Average(session => session.FramesPerSecond)),
        Round(sessions.Average(session => session.HighestCpuCelsius)),
        Round(sessions.Average(session => session.HighestGpuCelsius)));

    private static int? Round(double? value) => value is { } known ? (int)Math.Round(known) : null;
}
