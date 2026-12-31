namespace PcTwin.Core.Games;

/// <summary>Finds out when a game starts and ends, and sums it up. A game is a full-screen program that uses the graphics card.</summary>
public sealed class GameSessionTracker
{
    private const double GameGpuLoad = 40;

    private static readonly TimeSpan _startDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan _toleratedAbsence = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan _shortestSession = TimeSpan.FromMinutes(5);

    private GameRecording? _recording;

    /// <summary>Game being played, null when there is none.</summary>
    public ForegroundProgram? Current => IsStarted ? _recording?.Program : null;

    private bool IsStarted => _recording is { } recording && recording.PlayedTime >= _startDelay;

    /// <summary>To call every second. Returns the summary of a game that has just ended.</summary>
    public GameSession? Update(GameSample sample)
    {
        ArgumentNullException.ThrowIfNull(sample);
        GameSession? completed = null;
        if (_recording is { } recording && !Continues(recording, sample))
        {
            completed = Finish();
        }

        if (_recording is null)
        {
            if (sample.Program is { IsFullScreen: true } program && sample.GpuLoad >= GameGpuLoad)
            {
                _recording = new GameRecording(program, sample.At);
                _recording.Add(sample);
            }
        }
        else if (sample.Program?.ProcessId == _recording.Program.ProcessId)
        {
            _recording.Add(sample);
        }

        return completed;
    }

    public void AddBackgroundPrograms(IReadOnlyList<ProgramLoad> programs) => _recording?.AddBackgroundPrograms(programs);

    /// <summary>Ends the game in progress. Null when it was too short to say anything.</summary>
    public GameSession? Finish()
    {
        var recording = _recording;
        _recording = null;
        return recording is null || recording.PlayedTime < _shortestSession ? null : recording.Summarize();
    }

    private bool Continues(GameRecording recording, GameSample sample)
    {
        // Before the start delay, a loading video or a photo viewer must not count as a game.
        var isPlaying = sample.Program?.ProcessId == recording.Program.ProcessId;
        return IsStarted
            ? isPlaying || sample.At - recording.LastAt < _toleratedAbsence
            : isPlaying && sample.GpuLoad >= GameGpuLoad;
    }
}
