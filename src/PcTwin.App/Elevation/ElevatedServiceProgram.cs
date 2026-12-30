using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace PcTwin.App.Elevation;

/// <summary>
/// Runs the service program once as administrator, after the user has accepted the Windows prompt.
/// The app itself never gets these rights (ADR-0005, ADR-0007).
/// </summary>
internal sealed class ElevatedServiceProgram : IServiceProgram
{
    private const string FileName = "PcTwin.Service.exe";
    private const int CancelledByUser = 1223;

    // Installed: app\ and service\ are side by side.
    private static readonly string _installedPath =
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "service", FileName));

    private readonly string? _path = FindProgram();

    public bool IsAvailable => _path is not null;

    public bool IsInstalled => _path == _installedPath;

    public async Task<ProgramResult> RunAsync(IReadOnlyList<string> arguments, CancellationToken ct)
    {
        if (_path is null)
        {
            return ProgramResult.Failed;
        }

        try
        {
            using var process = Process.Start(new ProcessStartInfo(_path, arguments)
            {
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden,
            });
            if (process is null)
            {
                return ProgramResult.Failed;
            }

            await process.WaitForExitAsync(ct);
            return process.ExitCode == 0 ? ProgramResult.Done : ProgramResult.Failed;
        }
        catch (Win32Exception exception)
        {
            return exception.NativeErrorCode == CancelledByUser ? ProgramResult.Cancelled : ProgramResult.Failed;
        }
    }

    private static string? FindProgram()
    {
        string[] candidates =
        [
            _installedPath,
#if DEBUG
            AppContext.BaseDirectory.Replace("PcTwin.App", "PcTwin.Service", StringComparison.Ordinal) + FileName,
#endif
        ];
        return candidates.FirstOrDefault(File.Exists);
    }
}
