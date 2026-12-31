using PcTwin.Core.Games;

namespace PcTwin.Unit.Tests.Games;

public class UpgradeAdviceTests
{
    [Fact]
    public void From_FewGames_GivesNoAdvice() =>
        Assert.Equal(new UpgradeAdvice(UpgradeTarget.NotEnoughGames, 4, 4), UpgradeAdvice.From(Games(4, GameLimit.Cpu)));

    [Fact]
    public void From_ShortGames_AreNotCounted() =>
        Assert.Equal(UpgradeTarget.NotEnoughGames, UpgradeAdvice.From(Games(9, GameLimit.Cpu, minutes: 6)).Target);

    [Theory]
    [InlineData(GameLimit.Cpu, UpgradeTarget.Cpu)]
    [InlineData(GameLimit.Gpu, UpgradeTarget.Gpu)]
    [InlineData(GameLimit.Screen, UpgradeTarget.Nothing)]
    [InlineData(GameLimit.Unclear, UpgradeTarget.Unclear)]
    public void From_FourGamesOutOfFive_NamesThePart(GameLimit limit, UpgradeTarget expected)
    {
        var advice = UpgradeAdvice.From([.. Games(4, limit), .. Games(1, GameLimit.Unclear)]);

        Assert.Equal(expected, advice.Target);
        Assert.Equal(expected == UpgradeTarget.Unclear ? 0 : 4, advice.MatchingSessions);
    }

    [Fact]
    public void From_DependsOnTheGame_StaysUnclear() => Assert.Equal(
        UpgradeTarget.Unclear, UpgradeAdvice.From([.. Games(5, GameLimit.Cpu), .. Games(5, GameLimit.Gpu)]).Target);

    [Fact]
    public void From_FullMemory_ComesFirst() => Assert.Equal(
        UpgradeTarget.Memory,
        UpgradeAdvice.From(Games(5, GameLimit.Cpu).Select(game => game with { HighestMemoryLoad = 94 })).Target);

    [Fact]
    public void Of_GamePlayedBeforeAndAfter_IsCompared()
    {
        var log = new GameLog(
            [
                Game("RDR2", day: 1, rate: 80, celsius: 85),
                Game("RDR2", day: 2, rate: 90, celsius: 83),
                Game("GTA5", day: 2, rate: 140, celsius: 80),
                Game("RDR2", day: 5, rate: 102, celsius: 78),
            ],
            new PcChange(Snapshots.CapturedAt.AddDays(4), "XMP"));

        Assert.Equal(
            [new GameComparison("RDR2", new GameFigures(2, 85, 84, null), new GameFigures(1, 102, 78, null))],
            GameComparison.Of(log));
        Assert.Empty(GameComparison.Of(log with { LastChange = null }));
    }

    private static GameSession Game(string name, int day, double rate, int celsius) =>
        new(name, Snapshots.CapturedAt.AddDays(day), 60) { FramesPerSecond = rate, HighestCpuCelsius = celsius };

    private static IEnumerable<GameSession> Games(int count, GameLimit limit, int minutes = 60) => Enumerable.Repeat(
        new GameSession("RDR2", Snapshots.CapturedAt, minutes) { Limit = limit, LimitPercent = 80 }, count);
}
