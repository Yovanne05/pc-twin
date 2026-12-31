using PcTwin.App.Games;
using PcTwin.App.Web;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Games;
using PcTwin.Core.Hardware;
using PcTwin.Core.Twin;
using PcTwin.Infrastructure.Games;
using PcTwin.Integration.Tests.Support;

namespace PcTwin.Integration.Tests.Games;

public sealed class GamesFeatureTests : IDisposable
{
    private readonly TemporaryData _data = new();
    private readonly ManualTime _time = new(new DateTimeOffset(2026, 12, 30, 20, 0, 0, TimeSpan.Zero));

    public void Dispose() => _data.Dispose();

    [Fact]
    public async Task RunAsync_WindowClosedDuringAGame_KeepsIt()
    {
        using var closing = new CancellationTokenSource();
        var feature = Create();
        var running = feature.RunAsync(closing.Token);
        Play(feature, TimeSpan.FromMinutes(6));
        Assert.Equal("RDR2", Read(feature).CurrentGame);

        await closing.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => running);

        // Read again from the file, as at the next start.
        var session = Assert.Single(Read(Create()).Sessions);
        Assert.Equal(("RDR2", 6), (session.Game, session.Minutes));
    }

    [Fact]
    public async Task TryApply_ChangeMarked_IsKeptUntilCleared()
    {
        var feature = Create();
        await Apply(feature, new MarkChangeRequest("  XMP  "));
        Assert.Equal(new PcChange(_time.GetUtcNow(), "XMP"), Read(Create()).LastChange);

        await Apply(feature, new MarkChangeRequest(" "));
        await Apply(feature, new MarkChangeRequest(new string('x', 61)));
        Assert.Equal("XMP", Read(feature).LastChange?.Label);

        await Apply(feature, new ClearChangeRequest());
        Assert.Null(Read(Create()).LastChange);
    }

    [Fact]
    public void Read_BackgroundLoad_FindsABusyProgramWithoutTheGame()
    {
        // This test itself plays the busy program.
        var reader = new BackgroundLoadReader();
        Assert.Empty(reader.Read(gameProcessId: 0));
        SpinFor(TimeSpan.FromMilliseconds(400));

        using var self = System.Diagnostics.Process.GetCurrentProcess();
        Assert.Contains(reader.Read(gameProcessId: 0), load => load.Name == self.ProcessName && load.Percent > 1);
        SpinFor(TimeSpan.FromMilliseconds(200));
        Assert.DoesNotContain(reader.Read(self.Id), load => load.Name == self.ProcessName);
    }

    [Fact]
    public void Read_Foreground_NeverFails() => new ForegroundReader().Read();

    private static GamesState Read(GamesFeature feature) => Assert.IsType<GamesState>(feature.State);

    private static Task Apply(GamesFeature feature, PageRequest request) =>
        feature.TryApply(request, TestContext.Current.CancellationToken) ?? throw new InvalidOperationException("Not applied.");

    private static void SpinFor(TimeSpan duration)
    {
        var start = System.Diagnostics.Stopwatch.GetTimestamp();
        while (System.Diagnostics.Stopwatch.GetElapsedTime(start) < duration)
        {
            Thread.SpinWait(1000);
        }
    }

    private GamesFeature Create() => new(
        new FakeForeground(),
        new NoBackground(),
        new GameLogFile(_data.Paths.Folder),
        () => DiagnosticFacts.None,
        _time);

    private void Play(GamesFeature feature, TimeSpan duration)
    {
        for (var end = _time.GetUtcNow() + duration; _time.GetUtcNow() <= end; _time.Advance(TimeSpan.FromSeconds(1)))
        {
            var card = new HardwareComponent(
                "/gpu", "RTX", ComponentKind.Gpu, [new SensorReading("/gpu/load", "GPU Core", SensorKind.Load, 98)]);
            var snapshot = new HardwareSnapshot(
                HardwareSnapshot.CurrentProtocolVersion, _time.GetUtcNow(), [card], Frames: []);
            feature.Update(new TwinState(ConnectionStatus.Connected, snapshot, []));
        }
    }

    private sealed class FakeForeground : IForegroundReader
    {
        public ForegroundProgram Read() => new(7, "RDR2", IsFullScreen: true);
    }

    private sealed class NoBackground : IBackgroundLoadReader
    {
        public IReadOnlyList<ProgramLoad> Read(int gameProcessId) => [];
    }
}
