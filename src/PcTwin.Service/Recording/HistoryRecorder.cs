using PcTwin.Service.Sensors;
using PcTwin.Storage.History;
using PcTwin.Storage.Settings;

namespace PcTwin.Service.Recording;

/// <summary>Records the sensors while the setting is on. Reads no sensor while it is off.</summary>
internal sealed class HistoryRecorder(ISensorReader reader, HistoryRecorderOptions options, TimeProvider timeProvider)
{
    private readonly SettingsFile _settings = new(options.Paths);
    private readonly HistoryWriter _writer = new(options.Paths);
    private readonly MinuteAggregator _aggregator = new();
    private long? _sessionId;
    private DateTimeOffset _nextCleanup;

    /// <summary>To call at a regular interval.</summary>
    public void Tick()
    {
        if (!_settings.Read().IsHistoryEnabled)
        {
            Stop();
            return;
        }

        var now = timeProvider.GetUtcNow();
        if (_sessionId is null)
        {
            options.PrepareFolder(options.Paths);
            _sessionId = _writer.StartSession(now);
        }

        if (now >= _nextCleanup)
        {
            _writer.DeleteBefore(now - options.Retention);
            _nextCleanup = now.AddDays(1);
        }

        if (_aggregator.Add(reader.Read()) is { } minute)
        {
            _writer.Save(_sessionId.Value, minute, now);
        }
    }

    /// <summary>Saves the minute in progress and ends the session.</summary>
    public void Stop()
    {
        if (_sessionId is not { } sessionId)
        {
            return;
        }

        _sessionId = null;
        if (_aggregator.Flush() is { } minute)
        {
            _writer.Save(sessionId, minute, timeProvider.GetUtcNow());
        }
    }
}
