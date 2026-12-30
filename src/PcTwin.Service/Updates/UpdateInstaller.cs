using PcTwin.Infrastructure;
using PcTwin.Infrastructure.Updates;

namespace PcTwin.Service.Updates;

/// <summary>
/// Applies <c>update</c>: finds, downloads and checks the latest version, then starts its installer.
/// Runs once, as administrator. The service itself never uses the network.
/// </summary>
internal sealed class UpdateInstaller(ReleaseFeed feed, InstallerDownload download, UpdateInstallerOptions options)
{
    private static readonly TimeSpan _timeout = TimeSpan.FromMinutes(10);

    /// <summary>Returns the exit code of the program: 0 once the installer has started.</summary>
    public async Task<int> RunAsync(DataPaths paths, Version current, TextWriter error)
    {
        using var timeout = new CancellationTokenSource(_timeout);
        try
        {
            if (await feed.FindUpdateAsync(current, timeout.Token) is not { } release)
            {
                error.WriteLine("Aucune version plus récente.");
                return 1;
            }

            // Only administrators can write here: nobody can swap the installer after the check.
            options.PrepareFolder();
            Directory.CreateDirectory(paths.Updates);
            options.StartInstaller(await download.SaveAsync(release, paths.Updates, timeout.Token));
            return 0;
        }
        catch (Exception exception) when (exception is
            HttpRequestException or OperationCanceledException or IOException or InvalidDataException or UnauthorizedAccessException)
        {
            error.WriteLine($"Mise à jour impossible : {exception.Message}");
            return 1;
        }
    }
}
