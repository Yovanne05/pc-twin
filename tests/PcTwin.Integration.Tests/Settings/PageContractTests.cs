using System.Text.Json;
using System.Text.Json.Nodes;
using PcTwin.App.Settings;
using PcTwin.App.Web;
using PcTwin.Contracts.Transport;
using PcTwin.Storage.Settings;

namespace PcTwin.Integration.Tests.Settings;

/// <summary>Messages exchanged with the page. The fixture is also parsed by the web tests.</summary>
public class PageContractTests
{
    [Fact]
    public async Task Serialize_SettingsMessage_MatchesTheSharedFixture()
    {
        var state = new SettingsState(
            IsServiceAvailable: true,
            SettingChange.Idle,
            new HistoryState(IsEnabled: true, new DateTimeOffset(2026, 12, 30, 18, 0, 0, TimeSpan.Zero), 45056));
        var fixture = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "fixtures", "settings-state.json"),
            TestContext.Current.CancellationToken);

        var message = JsonSerializer.SerializeToNode(new PageMessage(PageMessageType.Settings, state), WireJson.Options);

        var expected = new JsonObject { ["type"] = "SETTINGS", ["payload"] = JsonNode.Parse(fixture) };
        Assert.True(JsonNode.DeepEquals(expected, message), message?.ToJsonString());
    }

    [Fact]
    public void TryParse_ChangeOfASetting_IsAccepted() => Assert.Equal(
        new PageRequest(PageRequestType.SetSetting, ServiceSetting.History, IsEnabled: true),
        PageRequest.TryParse("""{"type":"SET_SETTING","setting":"HISTORY","isEnabled":true}"""));

    [Theory]
    [InlineData("null")]
    [InlineData("\"SET_SETTING\"")]
    [InlineData("""{"type":"RUN","setting":"HISTORY","isEnabled":true}""")]
    [InlineData("""{"type":"SET_SETTING","setting":"OTHER","isEnabled":true}""")]
    [InlineData("""{"type":"SET_SETTING","setting":0,"isEnabled":true}""")]
    [InlineData("""{"type":"SET_SETTING","setting":"HISTORY"}""")]
    [InlineData("""{"type":"SET_SETTING","setting":"HISTORY","isEnabled":true,"path":"x"}""")]
    public void TryParse_AnythingElse_IsRefused(string json) => Assert.Null(PageRequest.TryParse(json));
}
