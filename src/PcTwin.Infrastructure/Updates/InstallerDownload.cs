using System.Security.Cryptography;
using PcTwin.Core.Updates;

namespace PcTwin.Infrastructure.Updates;

/// <summary>Downloads an installer and keeps it only if it is exactly the published one.</summary>
public sealed class InstallerDownload(HttpClient http)
{
    private const string FileName = "PcTwin-Setup.exe";
    private const long MaxBytes = 300L * 1024 * 1024;
    private const int BufferBytes = 128 * 1024;

    /// <summary>Returns the path of the checked installer.</summary>
    /// <exception cref="HttpRequestException">No network, or GitHub does not answer.</exception>
    /// <exception cref="InvalidDataException">The file is not the published one.</exception>
    public async Task<string> SaveAsync(AppRelease release, string folder, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(release);
        var path = Path.Combine(folder, FileName);
        var sha256 = await DownloadAsync(release.InstallerUrl, path, ct).ConfigureAwait(false);
        if (!string.Equals(sha256, release.Sha256, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(path);
            throw new InvalidDataException("The downloaded installer is not the published one.");
        }

        return path;
    }

    private async Task<string> DownloadAsync(Uri url, string path, CancellationToken ct)
    {
        using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using var source = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        await using var target = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

        var buffer = new byte[BufferBytes];
        int count;
        while ((count = await source.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
        {
            if (target.Length + count > MaxBytes)
            {
                throw new InvalidDataException("The installer is too large.");
            }

            hash.AppendData(buffer, 0, count);
            await target.WriteAsync(buffer.AsMemory(0, count), ct).ConfigureAwait(false);
        }

        return Convert.ToHexStringLower(hash.GetHashAndReset());
    }
}
