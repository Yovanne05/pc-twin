using PcTwin.Core.History;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;
using PcTwin.Service.Sensors;

namespace PcTwin.Service.History;

/// <summary>Records the sensors while the setting is on. Reads no sensor while it is off.</summary>
internal sealed class HistoryRecorder(
    ISensorReader reader,
    SettingsFile settings,
    HistoryWriter writer,
    HistoryRecorderOptions options,
    TimeProvider timeProvider)
{
    private readonly MinuteAggregator _aggregator = new();
    private long? _sessionId;
    private DateTimeOffset _nextCleanup;

    /// <summary>To call at a regular interval.</summary>
    public void Tick()
    {
        if (!settings.Read().IsHistoryEnabled)
        {
            Stop();
            return;
        }

        var now = timeProvider.GetUtcNow();
        if (_sessionId is null)
        {
            options.PrepareFolder();
            _sessionId = writer.StartSession(now);
        }

        if (now >= _nextCleanup)
        {
            writer.DeleteBefore(now - options.Retention);
            _nextCleanup = now.AddDays(1);
        }

        if (_aggregator.Add(reader.Read()) is { } minute)
        {
            writer.Save(_sessionId.Value, minute, now);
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
            writer.Save(sessionId, minute, timeProvider.GetUtcNow());
        }
    }
}
