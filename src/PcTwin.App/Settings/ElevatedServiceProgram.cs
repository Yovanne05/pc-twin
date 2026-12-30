using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using PcTwin.Storage.Settings;

namespace PcTwin.App.Settings;

/// <summary>
/// Runs the service program once as administrator, after the user has accepted the Windows prompt.
/// The app itself never gets these rights (ADR-0005).
/// </summary>
internal sealed class ElevatedServiceProgram : IServiceProgram
{
    private const string FileName = "PcTwin.Service.exe";
    private const int CancelledByUser = 1223;

    private readonly string? _path = FindProgram();

    public bool IsAvailable => _path is not null;

    public async Task<SettingChange> ApplyAsync(SetSettingCommand command, CancellationToken ct)
    {
        if (_path is null)
        {
            return SettingChange.Failed;
        }

        try
        {
            using var process = Process.Start(new ProcessStartInfo(_path, command.ToArguments())
            {
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden,
            });
            if (process is null)
            {
                return SettingChange.Failed;
            }

            await process.WaitForExitAsync(ct);
            return process.ExitCode == 0 ? SettingChange.Idle : SettingChange.Failed;
        }
        catch (Win32Exception exception)
        {
            return exception.NativeErrorCode == CancelledByUser ? SettingChange.Cancelled : SettingChange.Failed;
        }
    }

    private static string? FindProgram()
    {
        // Installed: app\ and service\ are side by side.
        string[] candidates =
        [
            Path.Combine(AppContext.BaseDirectory, "..", "service", FileName),
#if DEBUG
            AppContext.BaseDirectory.Replace("PcTwin.App", "PcTwin.Service", StringComparison.Ordinal) + FileName,
#endif
        ];
        return candidates.Select(Path.GetFullPath).FirstOrDefault(File.Exists);
    }
}
