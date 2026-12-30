using System.Windows;
using PcTwin.App.Settings;
using PcTwin.App.Twin;
using PcTwin.Contracts.Transport;
using PcTwin.Core.Diagnostics;
using PcTwin.Storage;

namespace PcTwin.App;

/// <summary>Composition root: the only place where the parts are wired together.</summary>
public partial class App : Application
{
    // The installer waits for this name to disappear: same value in installer/pc-twin.iss.
    private const string MutexName = "PcTwin.App";

    // Held until the process ends.
    private static Mutex? _singleInstance;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _singleInstance = new Mutex(initiallyOwned: false, MutexName, out var isFirst);
        if (!isFirst)
        {
            // The service only talks to one app at a time.
            MessageBox.Show("PC Twin est déjà ouvert.", "PC Twin", MessageBoxButton.OK, MessageBoxImage.Information);
            Shutdown();
            return;
        }

        var feed = new TwinStateFeed(SensorPipe.Name, DiagnosticEngine.CreateDefault());
        var settings = new SettingsController(DataPaths.Default, new ElevatedServiceProgram());
        new MainWindow(feed, settings).Show();
    }
}
