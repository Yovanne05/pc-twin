using PcTwin.Core.Games;

namespace PcTwin.Unit.Tests.Games;

public class FrameCounterTests
{
    private readonly FrameCounter _counter = new();

    [Fact]
    public void Drain_RegularImages_GivesTheRateOfEachProgram()
    {
        Show(processId: 1, from: 0, count: 101, every: 10);
        Show(processId: 2, from: 0, count: 31, every: 40);

        var rates = _counter.Drain();

        Assert.Equal([(1, 100d, 10d), (2, 25d, 40d)], rates.Select(rate => (rate.ProcessId, rate.FramesPerSecond, rate.SlowestMilliseconds)));
    }

    [Fact]
    public void Drain_OneSlowImage_ShowsUpAsTheSlowest()
    {
        Show(1, from: 0, count: 50, every: 10);
        Show(1, from: 610, count: 40, every: 10);

        Assert.Equal(120, Assert.Single(_counter.Drain()).SlowestMilliseconds);
    }

    [Fact]
    public void Drain_CalledEverySecond_LosesNoImageInBetween()
    {
        Show(1, from: 0, count: 100, every: 10);
        _counter.Drain();
        Show(1, from: 1000, count: 100, every: 10);

        Assert.Equal(100, Assert.Single(_counter.Drain()).FramesPerSecond);
    }

    [Fact]
    public void Drain_ProgramClosed_IsForgotten()
    {
        Show(1, from: 0, count: 100, every: 10);
        _counter.Drain();

        Assert.Empty(_counter.Drain());
        _counter.Add(1, 60_000);
        Assert.Empty(_counter.Drain());
    }

    private void Show(int processId, double from, int count, double every)
    {
        for (var index = 0; index < count; index++)
        {
            _counter.Add(processId, from + (index * every));
        }
    }
}
