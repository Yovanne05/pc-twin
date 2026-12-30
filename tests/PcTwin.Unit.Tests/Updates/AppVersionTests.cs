using PcTwin.Core.Updates;

namespace PcTwin.Unit.Tests.Updates;

public class AppVersionTests
{
    [Fact]
    public void TryParseTag_ThreeNumbers_IsAVersion() =>
        Assert.Equal(new Version(1, 2, 10), AppVersion.TryParseTag("v1.2.10"));

    [Theory]
    [InlineData("")]
    [InlineData("1.2.3")]
    [InlineData("v1.2")]
    [InlineData("v1.2.3.4")]
    [InlineData("v01.2.3")]
    [InlineData("v1.2.3-beta")]
    [InlineData("v1.2.3/..")]
    public void TryParseTag_AnythingElse_IsRefused(string tag) => Assert.Null(AppVersion.TryParseTag(tag));

    [Fact]
    public void Of_Assembly_CanBeComparedWithATag() =>
        Assert.Equal(-1, AppVersion.Of(typeof(AppVersion).Assembly).Revision);
}
