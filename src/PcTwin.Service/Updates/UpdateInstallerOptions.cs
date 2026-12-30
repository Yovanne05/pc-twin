using System.Diagnostics;

namespace PcTwin.Service.Updates;

internal sealed record UpdateInstallerOptions
{
    // RELAUNCH is read by installer/pc-twin.iss: it waits for the app to close, then opens the new one.
    private const string SilentArguments = "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /RELAUNCH=1";

    /// <summary>Creates the data folder with the right access. Does nothing in tests, which are not administrator.</summary>
    public required Action PrepareFolder { get; init; }

    /// <summary>Does not wait: the installer replaces the program that is running now.</summary>
    public Action<string> StartInstaller { get; init; } = path => Process.Start(path, SilentArguments).Dispose();
}
