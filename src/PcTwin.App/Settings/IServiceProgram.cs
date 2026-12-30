using PcTwin.Storage.Settings;

namespace PcTwin.App.Settings;

/// <summary>The service program, seen from the app: it can only change a setting.</summary>
internal interface IServiceProgram
{
    bool IsAvailable { get; }

    Task<SettingChange> ApplyAsync(SetSettingCommand command, CancellationToken ct);
}
