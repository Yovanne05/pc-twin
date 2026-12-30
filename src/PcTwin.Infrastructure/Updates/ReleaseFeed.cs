using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using PcTwin.Core.Updates;

namespace PcTwin.Infrastructure.Updates;

/// <summary>Finds the latest version published on GitHub.</summary>
public sealed partial class ReleaseFeed(HttpClient http)
{
    // Constants on purpose: nothing outside this file can send the updates somewhere else.
    private const string Repository = "Yovanne05/pc-twin";

    private static readonly Uri _latestUrl = new($"https://api.github.com/repos/{Repository}/releases/latest");
    private static readonly JsonSerializerOptions _json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Null when there is nothing newer than <paramref name="current"/>.</summary>
    /// <exception cref="HttpRequestException">No network, or GitHub does not answer.</exception>
    /// <exception cref="InvalidDataException">The release is not one of ours, or is incomplete.</exception>
    public async Task<AppRelease?> FindUpdateAsync(Version current, CancellationToken ct)
    {
        using var response = await http.GetAsync(_latestUrl, ct).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            // Nothing has been published yet.
            return null;
        }

        response.EnsureSuccessStatusCode();
        var release = ToAppRelease(await ReadAsync(response, ct).ConfigureAwait(false));
        return release.Version > current ? release : null;
    }

    private static async Task<GitHubRelease> ReadAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<GitHubRelease>(_json, ct).ConfigureAwait(false)
                ?? throw new InvalidDataException("The release is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("The release is not valid JSON.", exception);
        }
    }

    private static AppRelease ToAppRelease(GitHubRelease release)
    {
        var version = AppVersion.TryParseTag(release.TagName ?? string.Empty)
            ?? throw new InvalidDataException("The tag of the release is not a version.");
        var installer = $"PcTwin-Setup-{version}.exe";
        var digest = release.Assets?.FirstOrDefault(asset => asset.Name == installer)?.Digest;
        if (digest is null || !Sha256Digest().IsMatch(digest))
        {
            throw new InvalidDataException("The release has no installer with a digest.");
        }

        return new AppRelease(
            version,
            new Uri($"https://github.com/{Repository}/releases/download/v{version}/{installer}"),
            digest["sha256:".Length..]);
    }

    [GeneratedRegex("^sha256:[0-9a-f]{64}$", RegexOptions.CultureInvariant)]
    private static partial Regex Sha256Digest();

    private sealed record GitHubRelease(string? TagName, IReadOnlyList<GitHubAsset>? Assets);

    private sealed record GitHubAsset(string? Name, string? Digest);
}
