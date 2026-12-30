using PcTwin.Storage;
using PcTwin.Storage.History;
using PcTwin.Storage.Settings;

namespace PcTwin.App.Settings;

/// <summary>Reads the settings and asks the service program to change them.</summary>
internal sealed class SettingsController(DataPaths paths, IServiceProgram program)
{
    private readonly SettingsFile _settings = new(paths);
    private readonly HistoryReader _history = new(paths);
    private SettingChange _lastChange = SettingChange.Idle;

    public event EventHandler? Changed;

    public SettingsState Read()
    {
        var history = _history.ReadStatus();
        return new SettingsState(
            program.IsAvailable,
            _lastChange,
            new HistoryState(_settings.Read().IsHistoryEnabled, history.LastRecordedAt, history.SizeBytes));
    }

    public async Task ApplyAsync(SetSettingCommand command, CancellationToken ct)
    {
        // One Windows prompt at a time.
        if (_lastChange == SettingChange.Pending)
        {
            return;
        }

        SetLastChange(SettingChange.Pending);
        var result = SettingChange.Failed;
        try
        {
            result = await program.ApplyAsync(command, ct);
        }
        finally
        {
            SetLastChange(result);
        }
    }

    private void SetLastChange(SettingChange change)
    {
        _lastChange = change;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
