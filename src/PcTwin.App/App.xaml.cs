using System.Windows;
using PcTwin.App.Twin;
using PcTwin.Contracts.Transport;
using PcTwin.Core.Diagnostics;

namespace PcTwin.App;

/// <summary>Composition root: the only place where the parts are wired together.</summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var feed = new TwinStateFeed(SensorPipe.Name, DiagnosticEngine.CreateDefault());
        new MainWindow(feed).Show();
    }
}
