using PcTwin.App.Alerts;
using PcTwin.Core.Alerts;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Settings;
using PcTwin.Core.Twin;
using PcTwin.Infrastructure.Settings;
using PcTwin.Integration.Tests.Support;

namespace PcTwin.Integration.Tests.Alerts;

public sealed class HeatAlerterTests : IDisposable
{
    private readonly TemporaryData _data = new();
    private readonly RecordingDisplay _display = new();

    public void Dispose() => _data.Dispose();

    [Fact]
    public void Update_StaysHot_NamesTheComponentAndItsTemperature()
    {
        StayHot();

        Assert.Equal([("Surchauffe critique", "Test CPU : 97 °C depuis plus de 30 secondes.")], _display.Alerts);
    }

    [Fact]
    public void Update_AlertsTurnedOff_ShowsNothing()
    {
        new PreferencesFile(_data.Paths.Folder).Write(new AppPreferences(IsHeatAlertEnabled: false));

        StayHot();

        Assert.Empty(_display.Alerts);
    }

    private void StayHot()
    {
        var alerter = new HeatAlerter(new HeatAlertPolicy(), new PreferencesFile(_data.Paths.Folder), _display);
        var time = new ManualTime(DateTimeOffset.UnixEpoch);
        var sensors = new StubSensorReader(time) { Temperature = 97 };
        var engine = DiagnosticEngine.CreateDefault();
        for (var second = 0; second < 60; second++)
        {
            alerter.Update(TwinState.From(sensors.Read(), DiagnosticFacts.None, engine));
            time.Advance(TimeSpan.FromSeconds(1));
        }

        alerter.Update(TwinState.Disconnected);
    }

    private sealed class RecordingDisplay : IAlertDisplay
    {
        public List<(string Title, string Text)> Alerts { get; } = [];

        public void Show(string title, string text) => Alerts.Add((title, text));
    }
}
