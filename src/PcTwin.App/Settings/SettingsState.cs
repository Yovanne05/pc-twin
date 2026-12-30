namespace PcTwin.App.Settings;

/// <summary>What the settings screen shows. Its JSON shape is locked by tests/fixtures/settings-state.json.</summary>
internal sealed record SettingsState(bool IsServiceAvailable, SettingChange Change, HistoryState History);

internal sealed record HistoryState(bool IsEnabled, DateTimeOffset? LastRecordedAt, long SizeBytes);

/// <summary>Result of the last change asked by the user.</summary>
internal enum SettingChange
{
    /// <summary>Nothing asked, or done.</summary>
    Idle,

    /// <summary>Windows is asking for the administrator rights.</summary>
    Pending,
    Cancelled,
    Failed,
}
