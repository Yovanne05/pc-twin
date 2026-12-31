using PcTwin.Core.Games;
using PcTwin.Core.Hardware;

namespace PcTwin.Unit.Tests.Games;

public class GameSessionTrackerTests
{
    private static readonly ForegroundProgram _game = new(7, "RDR2", IsFullScreen: true);
    private static readonly ForegroundProgram _chat = new(8, "Discord", IsFullScreen: false);

    private readonly GameSessionTracker _tracker = new();
    private DateTimeOffset _now = Snapshots.CapturedAt;

    [Fact]
    public void Update_GamePlayedThenClosed_IsSummedUp()
    {
        Play(600, _game, gpu: 99);
        Assert.Equal("RDR2", _tracker.Current?.Name);

        var session = Play(200, program: null, gpu: 5);

        Assert.Equal(("RDR2", 10, GameLimit.Gpu, 100), (session?.Game, session?.Minutes, session?.Limit, session?.LimitPercent));
        Assert.Null(session?.FramesPerSecond);
        Assert.Null(session?.Stutters);
        Assert.Null(_tracker.Current);
    }

    [Fact]
    public void Update_ShortSwitchToAnotherProgram_KeepsTheSameSession()
    {
        Play(300, _game, gpu: 99);
        Assert.Null(Play(60, _chat, gpu: 10));
        Play(300, _game, gpu: 99);

        // The minute spent elsewhere is not played time.
        Assert.Equal(10, _tracker.Finish()?.Minutes);
    }

    [Theory]
    [InlineData("chrome", true, 10)]
    [InlineData("Blender", false, 100)]
    public void Update_VideoOrWindowedWork_IsNotAGame(string name, bool isFullScreen, double gpu)
    {
        Play(900, new ForegroundProgram(9, name, isFullScreen), gpu);

        Assert.Null(_tracker.Current);
        Assert.Null(_tracker.Finish());
    }

    [Fact]
    public void Finish_TooShort_IsNotKept()
    {
        Play(200, _game, gpu: 99);

        Assert.Null(_tracker.Finish());
    }

    [Fact]
    public void Finish_ImagesCounted_GivesRateAndStutters()
    {
        Play(400, _game, gpu: 99, new FrameRate(7, 100, 12));
        Play(3, _game, gpu: 99, new FrameRate(7, 100, 180));

        var session = _tracker.Finish();

        Assert.Equal((100d, 3), (session?.FramesPerSecond, session?.Stutters));
    }

    [Fact]
    public void Finish_BackgroundPrograms_KeepsTheHeavyOnes()
    {
        Play(400, _game, gpu: 99);
        _tracker.AddBackgroundPrograms([new("chrome", 10), new("svchost", 0.5)]);
        _tracker.AddBackgroundPrograms([new("chrome", 6)]);

        Assert.Equal([new ProgramLoad("chrome", 8)], _tracker.Finish()?.BackgroundPrograms);
    }

    [Theory]
    [InlineData(99, 50, 60, 240, GameLimit.Gpu)]
    [InlineData(70, 95, 90, 240, GameLimit.Cpu)]
    [InlineData(70, 50, 90, 240, GameLimit.Unclear)]
    [InlineData(99, 95, 239, 240, GameLimit.Screen)]
    public void Limit_LoadsAndImages_NameTheCulprit(double gpu, double thread, double rate, int hertz, GameLimit expected)
    {
        var sample = new GameSample(_now, _game)
        {
            GpuLoad = gpu,
            BusiestThreadLoad = thread,
            Frames = new FrameRate(7, rate, 10),
            ScreenHertz = hertz,
        };

        Assert.Equal(expected, sample.Limit);
    }

    [Fact]
    public void From_Snapshot_ReadsTheBusiestCardAndTheImagesOfTheGame()
    {
        var snapshot = Snapshots.Of(
            Component(ComponentKind.Cpu, "CPU", ("CPU Total", 40), ("CPU Core Max", 97)),
            Component(ComponentKind.Gpu, "Integrated", ("GPU Core", 2)),
            Component(ComponentKind.Gpu, "RTX", ("GPU Core", 88)),
            Component(ComponentKind.Memory, "Virtual Memory", ("Memory", 95)),
            Component(ComponentKind.Memory, "Total Memory", ("Memory", 60)))
            with
        { Frames = [new FrameRate(1, 60, 17), new FrameRate(7, 120, 9)] };

        var sample = GameSample.From(snapshot, _game);

        Assert.Equal((40d, 97d, 88d, 60d), (sample.CpuLoad, sample.BusiestThreadLoad, sample.GpuLoad, sample.MemoryLoad));
        Assert.Equal(120, sample.Frames?.FramesPerSecond);
    }

    private static HardwareComponent Component(ComponentKind kind, string name, params (string Sensor, double Load)[] loads) =>
        new($"/{name}", name, kind, [.. loads.Select(load => new SensorReading($"/{name}/{load.Sensor}", load.Sensor, SensorKind.Load, load.Load))]);

    private GameSession? Play(int seconds, ForegroundProgram? program, double gpu, FrameRate? frames = null)
    {
        GameSession? completed = null;
        for (var second = 0; second < seconds; second++)
        {
            completed = _tracker.Update(new GameSample(_now, program) { GpuLoad = gpu, Frames = frames }) ?? completed;
            _now += TimeSpan.FromSeconds(1);
        }

        return completed;
    }
}
