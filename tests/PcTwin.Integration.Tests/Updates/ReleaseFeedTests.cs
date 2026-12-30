using PcTwin.Infrastructure.Updates;
using PcTwin.Integration.Tests.Support;

namespace PcTwin.Integration.Tests.Updates;

public class ReleaseFeedTests
{
    private static readonly Version _current = new(0, 2, 0);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("v0.2.1", "0.2.1")]
    [InlineData("v0.10.0", "0.10.0")]
    [InlineData("v0.2.0", null)]
    [InlineData("v0.1.9", null)]
    public async Task FindUpdateAsync_AnyRelease_OnlyReturnsANewerOne(string tag, string? expected)
    {
        using var gitHub = new FakeGitHub { Tag = tag };
        using var http = gitHub.CreateClient();

        var release = await new ReleaseFeed(http).FindUpdateAsync(_current, Ct);

        Assert.Equal(expected, release?.Version.ToString());
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("""{"tag_name":"v9.0.0","assets":[]}""")]
    [InlineData("""{"tag_name":"v9.0.0","assets":[{"name":"PcTwin-Setup-9.0.0.exe","digest":null}]}""")]
    [InlineData("""{"tag_name":"v9.0.0","assets":[{"name":"PcTwin-Setup-9.0.0.exe","digest":"md5:00"}]}""")]
    [InlineData("""{"tag_name":"v9.0.0/../../evil","assets":[]}""")]
    public async Task FindUpdateAsync_UnexpectedRelease_IsRefused(string json)
    {
        using var gitHub = new FakeGitHub { RawRelease = json };
        using var http = gitHub.CreateClient();

        await Assert.ThrowsAsync<InvalidDataException>(() => new ReleaseFeed(http).FindUpdateAsync(_current, Ct));
    }
}
