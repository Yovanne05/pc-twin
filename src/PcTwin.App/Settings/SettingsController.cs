using PcTwin.Core.Settings;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;

namespace PcTwin.App.Settings;

/// <summary>Reads the settings and asks the service program to change them.</summary>
internal sealed class SettingsController(SettingsFile settings, HistoryReader history, IServiceProgram program)
{
    private SettingChange _lastChange = SettingChange.Idle;

    public event EventHandler? Changed;

    public SettingsState Read()
    {
        var status = history.ReadStatus();
        return new SettingsState(
            program.IsAvailable,
            _lastChange,
            new HistoryState(settings.Read().IsHistoryEnabled, status.LastRecordedAt, status.SizeBytes));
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
