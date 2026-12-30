using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PcTwin.Integration.Tests.Support;

/// <summary>Answers like GitHub, without the network. Any address that is not expected gets a 404.</summary>
internal sealed class FakeGitHub : HttpMessageHandler
{
    private const string Repository = "Yovanne05/pc-twin";

    public byte[] Installer { get; init; } = Encoding.UTF8.GetBytes("installer");

    public string Tag { get; init; } = "v0.3.0";

    public string? Digest { get; init; }

    public string? RawRelease { get; init; }

    public bool IsOffline { get; init; }

    public HttpClient CreateClient() => new(this, disposeHandler: false);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (IsOffline)
        {
            throw new HttpRequestException("offline");
        }

        var version = Tag.TrimStart('v');
        HttpContent? content = request.RequestUri?.AbsoluteUri switch
        {
            "https://api.github.com/repos/" + Repository + "/releases/latest" => new StringContent(RawRelease ?? Describe(version)),
            var url when url == $"https://github.com/{Repository}/releases/download/{Tag}/PcTwin-Setup-{version}.exe" =>
                new ByteArrayContent(Installer),
            _ => null,
        };
        return Task.FromResult(content is null
            ? new HttpResponseMessage(HttpStatusCode.NotFound)
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
    }

    private string Describe(string version) => JsonSerializer.Serialize(new
    {
        tag_name = Tag,
        html_url = "https://example.com/ignored",
        assets = new[]
        {
            new
            {
                name = $"PcTwin-Setup-{version}.exe",
                digest = Digest ?? $"sha256:{Convert.ToHexStringLower(SHA256.HashData(Installer))}",
                browser_download_url = "https://example.com/never-used.exe",
            },
        },
    });
}
