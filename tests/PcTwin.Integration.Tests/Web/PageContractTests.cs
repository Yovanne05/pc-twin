using System.Text.Json;
using System.Text.Json.Nodes;
using PcTwin.App.Fixes;
using PcTwin.App.Games;
using PcTwin.App.Health;
using PcTwin.App.Settings;
using PcTwin.App.Updates;
using PcTwin.App.Web;
using PcTwin.Core.Games;
using PcTwin.Core.Hardware;
using PcTwin.Core.Health;
using PcTwin.Core.History;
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
            new HistoryState(IsEnabled: true, new DateTimeOffset(2026, 12, 30, 18, 0, 0, TimeSpan.Zero), 45056),
            IsHeatAlertEnabled: true,
            IsFrameRateEnabled: false)));

    [Fact]
    public async Task Serialize_UpdateMessage_MatchesTheSharedFixture() => await AssertMatchesFixtureAsync(
        "UPDATE",
        "update-state.json",
        new PageMessage(PageMessageType.Update, new UpdateState(UpdateStatus.Available, "0.3.0")));

    [Fact]
    public async Task Serialize_HistoryMessage_MatchesTheSharedFixture()
    {
        var from = new DateTimeOffset(2026, 12, 30, 17, 0, 0, TimeSpan.Zero);
        await AssertMatchesFixtureAsync(
            "HISTORY",
            "temperature-history.json",
            new PageMessage(PageMessageType.History, new TemperatureHistory(
                HistoryRange.Hour,
                from,
                from.AddHours(1),
                60,
                [
                    new TemperatureSeries("AMD Ryzen 5 5600", ComponentKind.Cpu,
                    [
                        new TemperaturePoint(from, 52.5, 61),
                        new TemperaturePoint(from.AddMinutes(1), 60, 71.3),
                        new TemperaturePoint(from.AddMinutes(30), 48, 50),
                    ]),
                    new TemperatureSeries("NVIDIA GeForce RTX 5070", ComponentKind.Gpu, [new TemperaturePoint(from, 41, 43)]),
                ])));
    }

    [Fact]
    public async Task Serialize_HealthMessage_MatchesTheSharedFixture() => await AssertMatchesFixtureAsync(
        "HEALTH",
        "health-state.json",
        new PageMessage(PageMessageType.Health, new HealthState(
            [new Incident(new DateTimeOffset(2026, 12, 30, 17, 20, 0, TimeSpan.Zero), IncidentKind.HardwareError)],
            PeakWatts: 372,
            PowerSupplyWatts: 650,
            [
                new StartupProgram("user:Discord", "Discord", IsEnabled: true, CanChange: true),
                new StartupProgram("machine:SecurityHealth", "SecurityHealth", IsEnabled: true, CanChange: false),
            ])));

    [Fact]
    public async Task Serialize_FixMessage_MatchesTheSharedFixture() => await AssertMatchesFixtureAsync(
        "FIX",
        "fix-state.json",
        new PageMessage(PageMessageType.Fix, new FixState(
            FixKind.RefreshRate, FixStatus.WaitingForConfirmation, CanUndo: true, FreedBytes: null)));

    [Fact]
    public async Task Serialize_GamesMessage_MatchesTheSharedFixture()
    {
        var start = new DateTimeOffset(2026, 12, 30, 20, 0, 0, TimeSpan.Zero);
        await AssertMatchesFixtureAsync(
            "GAMES",
            "games-state.json",
            new PageMessage(PageMessageType.Games, new GamesState(
                "RDR2",
                [
                    new GameSession("Cyberpunk2077", start, 95)
                    {
                        Limit = GameLimit.Cpu,
                        LimitPercent = 82,
                        FramesPerSecond = 118.4,
                        Stutters = 12,
                        CpuLoad = 71,
                        GpuLoad = 78,
                        HighestCpuCelsius = 81,
                        HighestGpuCelsius = 66,
                        HighestMemoryLoad = 62,
                        BackgroundPrograms = [new ProgramLoad("chrome", 6.5)],
                    },
                    new GameSession("GoW", start.AddDays(-1), 40),
                ],
                new UpgradeAdvice(UpgradeTarget.Cpu, 4, 5),
                new PcChange(start.AddHours(-1), "Profil XMP 2"),
                [
                    new GameComparison(
                        "Cyberpunk2077", new GameFigures(3, 104, 84, 67), new GameFigures(1, 118, 81, null)),
                ])));
    }

    [Fact]
    public void TryParse_ChangeOfASetting_IsAccepted() => Assert.Equal(
        new SetSettingRequest(ServiceSetting.History, IsEnabled: true),
        PageRequest.TryParse("""{"type":"SET_SETTING","setting":"HISTORY","isEnabled":true}"""));

    [Fact]
    public void TryParse_ChangeOfTheHeatAlert_IsAccepted() => Assert.Equal(
        new SetHeatAlertRequest(IsEnabled: false),
        PageRequest.TryParse("""{"type":"SET_HEAT_ALERT","isEnabled":false}"""));

    [Fact]
    public void TryParse_ShowHistory_IsAccepted() => Assert.Equal(
        new ShowHistoryRequest(HistoryRange.Month),
        PageRequest.TryParse("""{"type":"SHOW_HISTORY","range":"MONTH"}"""));

    [Fact]
    public void TryParse_InstallUpdate_IsAccepted() =>
        Assert.Equal(new InstallUpdateRequest(), PageRequest.TryParse("""{"type":"INSTALL_UPDATE"}"""));

    [Fact]
    public void TryParse_OtherRequests_AreAccepted()
    {
        Assert.Equal(new SetPowerSupplyRequest(650), PageRequest.TryParse("""{"type":"SET_POWER_SUPPLY","watts":650}"""));
        Assert.Equal(new SetPowerSupplyRequest(null), PageRequest.TryParse("""{"type":"SET_POWER_SUPPLY","watts":null}"""));
        Assert.Equal(
            new SetStartupProgramRequest("user:Discord", IsEnabled: false),
            PageRequest.TryParse("""{"type":"SET_STARTUP_PROGRAM","id":"user:Discord","isEnabled":false}"""));
        Assert.Equal(new OpenStartupSettingsRequest(), PageRequest.TryParse("""{"type":"OPEN_STARTUP_SETTINGS"}"""));
        Assert.Equal(new MarkChangeRequest("XMP"), PageRequest.TryParse("""{"type":"MARK_CHANGE","label":"XMP"}"""));
        Assert.Equal(new ClearChangeRequest(), PageRequest.TryParse("""{"type":"CLEAR_CHANGE"}"""));
        Assert.Equal(
            new ApplyFixRequest(FixKind.TemporaryFiles),
            PageRequest.TryParse("""{"type":"APPLY_FIX","fix":"TEMPORARY_FILES"}"""));
        Assert.Equal(new ConfirmFixRequest(), PageRequest.TryParse("""{"type":"CONFIRM_FIX"}"""));
        Assert.Equal(new UndoFixRequest(), PageRequest.TryParse("""{"type":"UNDO_FIX"}"""));
    }

    [Theory]
    [InlineData("""{"type":"APPLY_FIX","fix":"REGISTRY"}""")]
    [InlineData("""{"type":"APPLY_FIX","fix":"TEMPORARY_FILES","folder":"C:\\\\"}""")]
    [InlineData("""{"type":"MARK_CHANGE","label":null}""")]
    [InlineData("{}")]
    [InlineData("""{"setting":"HISTORY","isEnabled":true}""")]
    [InlineData("""{"type":"INSTALL_UPDATE","url":"https://example.com"}""")]
    [InlineData("""{"type":"SHOW_HISTORY","range":"YEAR"}""")]
    [InlineData("""{"type":"SHOW_HISTORY"}""")]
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
