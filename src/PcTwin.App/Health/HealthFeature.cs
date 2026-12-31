using System.Diagnostics;
using System.IO;
using System.Security;
using PcTwin.App.Diagnostics;
using PcTwin.App.Web;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.Settings;

namespace PcTwin.App.Health;

/// <summary>Crashes, power supply and programs started with Windows.</summary>
internal sealed class HealthFeature(
    DiagnosticFactsFeed facts, PreferencesFile preferences, StartupPrograms startup) : IPageFeature
{
    private static readonly TimeSpan _refresh = TimeSpan.FromSeconds(30);

    public event EventHandler? Changed;

    public PageMessageType MessageType => PageMessageType.Health;

    public object State => new HealthState(
        facts.Current.Incidents,
        facts.PeakWatts,
        preferences.Read().PowerSupplyWatts,
        ReadStartup());

    public async Task RunAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(_refresh);
        do
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
        while (await timer.WaitForNextTickAsync(ct));
    }

    public Task? TryApply(PageRequest request, CancellationToken ct) => request switch
    {
        SetPowerSupplyRequest set => SetPowerSupply(set.Watts),
        SetStartupProgramRequest set => SetStartupProgram(set.Id, set.IsEnabled),
        OpenStartupSettingsRequest => OpenStartupSettings(),
        _ => null,
    };

    private Task SetPowerSupply(int? watts)
    {
        if (watts is null || AppPreferences.IsPlausiblePowerSupply(watts.Value))
        {
            Try(() => preferences.Write(preferences.Read() with { PowerSupplyWatts = watts }));
            facts.UpdatePower();
        }

        return NotifyChange();
    }

    private Task SetStartupProgram(string id, bool isEnabled)
    {
        Try(() => startup.TrySet(id, isEnabled));
        return NotifyChange();
    }

    private static Task OpenStartupSettings()
    {
        // Constant address of the Windows settings: nothing comes from the page.
        using var process = Process.Start(new ProcessStartInfo("ms-settings:startupapps") { UseShellExecute = true });
        return Task.CompletedTask;
    }

    private IReadOnlyList<StartupProgram> ReadStartup()
    {
        IReadOnlyList<StartupProgram> programs = [];
        Try(() => programs = startup.Read());
        return programs;
    }

    // The page shows the state that is read again: a refused change is simply not there.
    private static void Try(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or SecurityException)
        {
            // Protected by the company or by an antivirus.
        }
    }

    private Task NotifyChange()
    {
        Changed?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }
}
