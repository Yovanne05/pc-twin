using System.IO;
using PcTwin.App.Twin;
using PcTwin.App.Web;
using PcTwin.Core.Configuration;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Games;
using PcTwin.Core.Twin;
using PcTwin.Infrastructure.Games;

namespace PcTwin.App.Games;

/// <summary>Follows the games played, sums them up and draws advice from them.</summary>
internal sealed class GamesFeature(
    IForegroundReader foreground,
    IBackgroundLoadReader background,
    GameLogFile file,
    Func<DiagnosticFacts> facts,
    TimeProvider timeProvider) : IPageFeature, ITwinObserver
{
    private const int ShownSessions = 30;
    private static readonly TimeSpan _backgroundRefresh = TimeSpan.FromSeconds(10);

    private readonly GameSessionTracker _tracker = new();
    private GameLog _log = file.Read();
    private string? _currentGame;

    public event EventHandler? Changed;

    public PageMessageType MessageType => PageMessageType.Games;

    public object State => new GamesState(
        _currentGame,
        [.. _log.Sessions.Reverse().Take(ShownSessions)],
        UpgradeAdvice.From(_log.Sessions),
        _log.LastChange,
        GameComparison.Of(_log));

    public void Update(TwinState state)
    {
        if (state.Snapshot is not { } snapshot)
        {
            return;
        }

        var configuration = facts().Configuration;
        var completed = _tracker.Update(GameSample.From(snapshot, foreground.Read()) with
        {
            ScreenHertz = configuration.Displays.Max(display => (int?)display.CurrentHertz) ?? 0,
            IsGpuSlowedByHeat = configuration.GraphicsCards.Any(card => card.Slowdown.HasFlag(GraphicsSlowdown.Heat)),
        });
        Save(completed);
        if (_tracker.Current?.Name != _currentGame)
        {
            _currentGame = _tracker.Current?.Name;
            NotifyChange();
        }
    }

    public async Task RunAsync(CancellationToken ct)
    {
        // Saved during the closing itself: the program ends right after, without waiting for this task.
        ct.Register(() => Save(_tracker.Finish()));
        NotifyChange();
        using var timer = new PeriodicTimer(_backgroundRefresh);
        while (await timer.WaitForNextTickAsync(ct))
        {
            if (_tracker.Current is { } game)
            {
                _tracker.AddBackgroundPrograms(await Task.Run(() => background.Read(game.ProcessId), ct));
            }
        }
    }

    public Task? TryApply(PageRequest request, CancellationToken ct) => request switch
    {
        MarkChangeRequest { Label: var label } when label.Trim() is { Length: > 0 and <= PcChange.MaxLabelLength } text =>
            SetChange(new PcChange(timeProvider.GetUtcNow(), text)),
        MarkChangeRequest => Task.CompletedTask,
        ClearChangeRequest => SetChange(null),
        _ => null,
    };

    private Task SetChange(PcChange? change)
    {
        Write(_log with { LastChange = change });
        return Task.CompletedTask;
    }

    private void Save(GameSession? session)
    {
        if (session is not null)
        {
            Write(_log.Add(session));
        }
    }

    private void Write(GameLog log)
    {
        _log = log;
        try
        {
            file.Write(log);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Full disk: the game stays visible until the app closes.
        }

        NotifyChange();
    }

    private void NotifyChange() => Changed?.Invoke(this, EventArgs.Empty);
}
