namespace PcTwin.App.Settings;

/// <summary>What the settings screen shows. Its JSON shape is locked by tests/fixtures/settings-state.json.</summary>
internal sealed record SettingsState(
    bool IsServiceAvailable,
    SettingChange Change,
    HistoryState History,
    bool IsHeatAlertEnabled,
    bool IsFrameRateEnabled);

internal sealed record HistoryState(bool IsEnabled, DateTimeOffset? LastRecordedAt, long SizeBytes);
