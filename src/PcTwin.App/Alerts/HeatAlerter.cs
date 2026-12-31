using System.Globalization;
using PcTwin.App.Twin;
using PcTwin.Core.Alerts;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Hardware;
using PcTwin.Core.Twin;
using PcTwin.Infrastructure.Settings;

namespace PcTwin.App.Alerts;

/// <summary>Warns with a Windows notification when a component stays too hot, even behind a game.</summary>
internal sealed class HeatAlerter(HeatAlertPolicy policy, PreferencesFile preferences, IAlertDisplay display)
    : ITwinObserver
{
    public void Update(TwinState state)
    {
        if (state.Snapshot is not { } snapshot)
        {
            return;
        }

        // The policy always runs, so that turning alerts on does not announce old news.
        var alerts = policy.Update(state.Findings, snapshot.CapturedAt);
        if (alerts.Count == 0 || !preferences.Read().IsHeatAlertEnabled)
        {
            return;
        }

        var isCritical = alerts.Any(alert => alert.Severity == FindingSeverity.Critical);
        display.Show(
            isCritical ? "Surchauffe critique" : "Ça chauffe",
            string.Join('\n', alerts.Select(alert => Describe(alert, snapshot))));
    }

    // Written here and not in the page: Windows shows this text, not the page.
    private static string Describe(Finding alert, HardwareSnapshot snapshot)
    {
        var name = snapshot.Components.First(component => component.Id == alert.ComponentId).Name;
        var value = alert.MeasuredValue.ToString("0", CultureInfo.InvariantCulture);
        return $"{name} : {value} °C depuis plus de 30 secondes.";
    }
}
