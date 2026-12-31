using PcTwin.Core.Games;

namespace PcTwin.App.Games;

/// <summary>What the games screen shows. Its JSON shape is locked by tests/fixtures/games-state.json.</summary>
/// <param name="CurrentGame">Name of the game being played, or null.</param>
/// <param name="Sessions">Last games, most recent first.</param>
/// <param name="Advice">Which part is worth changing.</param>
/// <param name="LastChange">Change that the user wants to judge, or null.</param>
/// <param name="Comparisons">Games played before and after that change.</param>
internal sealed record GamesState(
    string? CurrentGame,
    IReadOnlyList<GameSession> Sessions,
    UpgradeAdvice Advice,
    PcChange? LastChange,
    IReadOnlyList<GameComparison> Comparisons);
