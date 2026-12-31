using System.IO;
using PcTwin.App.Elevation;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;

namespace PcTwin.App.Settings;

/// <summary>Reads the settings and asks the service program to change them.</summary>
internal sealed class SettingsController(
    SettingsFile settings, PreferencesFile preferences, HistoryReader history, IServiceProgram program)
{
    private SettingChange _lastChange = SettingChange.Idle;

    public event EventHandler? Changed;

    public SettingsState Read()
    {
        var status = history.ReadStatus();
        var service = settings.Read();
        return new SettingsState(
            program.IsAvailable,
            _lastChange,
            new HistoryState(service.IsHistoryEnabled, status.LastRecordedAt, status.SizeBytes),
            preferences.Read().IsHeatAlertEnabled,
            service.IsFrameRateEnabled);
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
            result = ToChange(await program.RunAsync(command.ToArguments(), ct));
        }
        finally
        {
            SetLastChange(result);
        }
    }

    /// <summary>A preference of the user: applied at once, without the Windows prompt.</summary>
    public void SetHeatAlert(bool isEnabled)
    {
        try
        {
            preferences.Write(preferences.Read() with { IsHeatAlertEnabled = isEnabled });
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            SetLastChange(SettingChange.Failed);
            return;
        }

        // A change of the service may be waiting for its own answer.
        SetLastChange(_lastChange == SettingChange.Pending ? SettingChange.Pending : SettingChange.Idle);
    }

    private static SettingChange ToChange(ProgramResult result) => result switch
    {
        ProgramResult.Done => SettingChange.Idle,
        ProgramResult.Cancelled => SettingChange.Cancelled,
        _ => SettingChange.Failed,
    };

    private void SetLastChange(SettingChange change)
    {
        _lastChange = change;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
