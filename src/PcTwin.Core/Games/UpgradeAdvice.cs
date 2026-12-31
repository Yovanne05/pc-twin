namespace PcTwin.Core.Games;

/// <summary>Which part is worth changing, from the games really played.</summary>
/// <param name="Target">The answer.</param>
/// <param name="MatchingSessions">Games that support it.</param>
/// <param name="SessionCount">Games looked at.</param>
public sealed record UpgradeAdvice(UpgradeTarget Target, int MatchingSessions, int SessionCount)
{
    public const int NeededSessions = 5;

    private const int MaxSessions = 20;
    private const int ShortestMinutes = 10;
    private const int FullMemoryLoad = 90;
    private const double ClearShare = 0.6;

    public static UpgradeAdvice From(IEnumerable<GameSession> sessions)
    {
        // Recent games only: older ones may come from before the last upgrade.
        var games = sessions.Where(session => session.Minutes >= ShortestMinutes).TakeLast(MaxSessions).ToList();
        if (games.Count < NeededSessions)
        {
            return new UpgradeAdvice(UpgradeTarget.NotEnoughGames, games.Count, games.Count);
        }

        // Full memory makes everything else look slow.
        var candidates = new (UpgradeTarget Target, int Count)[]
        {
            (UpgradeTarget.Memory, games.Count(game => game.HighestMemoryLoad >= FullMemoryLoad)),
            (UpgradeTarget.Cpu, games.Count(game => game.Limit == GameLimit.Cpu)),
            (UpgradeTarget.Gpu, games.Count(game => game.Limit == GameLimit.Gpu)),
            (UpgradeTarget.Nothing, games.Count(game => game.Limit == GameLimit.Screen)),
        };
        var (target, count) = candidates.FirstOrDefault(candidate => candidate.Count >= games.Count * ClearShare);
        return count == 0
            ? new UpgradeAdvice(UpgradeTarget.Unclear, 0, games.Count)
            : new UpgradeAdvice(target, count, games.Count);
    }
}

public enum UpgradeTarget
{
    NotEnoughGames,

    /// <summary>It depends on the game.</summary>
    Unclear,
    Memory,
    Cpu,
    Gpu,

    /// <summary>The PC already gives all that the screen can show.</summary>
    Nothing,
}
