using System.Text.Json;
using System.Text.Json.Nodes;
using PcTwin.App.Settings;
using PcTwin.App.Updates;
using PcTwin.App.Web;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.Transport;

namespace PcTwin.Integration.Tests.Web;

/// <summary>Messages exchanged with the page. The fixture is also parsed by the web tests.</summary>
public class PageContractTests
{
    [Fact]
    public async Task Serialize_SettingsMessage_MatchesTheSharedFixture() => await AssertMatchesFixtureAsync(
        "SETTINGS",
        "settings-state.json",
        new PageMessage(PageMessageType.Settings, new SettingsState(
            IsServiceAvailable: true,
            SettingChange.Idle,
            new HistoryState(IsEnabled: true, new DateTimeOffset(2026, 12, 30, 18, 0, 0, TimeSpan.Zero), 45056))));

    [Fact]
    public async Task Serialize_UpdateMessage_MatchesTheSharedFixture() => await AssertMatchesFixtureAsync(
        "UPDATE",
        "update-state.json",
        new PageMessage(PageMessageType.Update, new UpdateState(UpdateStatus.Available, "0.3.0")));

    [Fact]
    public void TryParse_ChangeOfASetting_IsAccepted() => Assert.Equal(
        new SetSettingRequest(ServiceSetting.History, IsEnabled: true),
        PageRequest.TryParse("""{"type":"SET_SETTING","setting":"HISTORY","isEnabled":true}"""));

    [Fact]
    public void TryParse_InstallUpdate_IsAccepted() =>
        Assert.Equal(new InstallUpdateRequest(), PageRequest.TryParse("""{"type":"INSTALL_UPDATE"}"""));

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"setting":"HISTORY","isEnabled":true}""")]
    [InlineData("""{"type":"INSTALL_UPDATE","url":"https://example.com"}""")]
    [InlineData("null")]
    [InlineData("\"SET_SETTING\"")]
    [InlineData("""{"type":"RUN","setting":"HISTORY","isEnabled":true}""")]
    [InlineData("""{"type":"SET_SETTING","setting":"OTHER","isEnabled":true}""")]
    [InlineData("""{"type":"SET_SETTING","setting":0,"isEnabled":true}""")]
    [InlineData("""{"type":"SET_SETTING","setting":"HISTORY"}""")]
    [InlineData("""{"type":"SET_SETTING","setting":"HISTORY","isEnabled":true,"path":"x"}""")]
    public void TryParse_AnythingElse_IsRefused(string json) => Assert.Null(PageRequest.TryParse(json));

    private static async Task AssertMatchesFixtureAsync(string type, string fixture, PageMessage message)
    {
        var payload = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "fixtures", fixture), TestContext.Current.CancellationToken);

        var actual = JsonSerializer.SerializeToNode(message, WireJson.Options);

        var expected = new JsonObject { ["type"] = type, ["payload"] = JsonNode.Parse(payload) };
        Assert.True(JsonNode.DeepEquals(expected, actual), actual?.ToJsonString());
    }
}
