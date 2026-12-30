using System.Windows;
using PcTwin.App.Elevation;
using PcTwin.App.Settings;
using PcTwin.App.Twin;
using PcTwin.App.Updates;
using PcTwin.App.Web;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Updates;
using PcTwin.Infrastructure;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;
using PcTwin.Infrastructure.Transport;
using PcTwin.Infrastructure.Updates;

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
        var program = new ElevatedServiceProgram();
        var settings = new SettingsController(
            new SettingsFile(DataPaths.Default), new HistoryReader(DataPaths.Default), program);
        var updates = new UpdateController(
            new ReleaseFeed(GitHubHttp.CreateClient()), program, AppVersion.Of(typeof(App).Assembly));
        updates.InstallerStarted += (_, _) => Shutdown();
        new MainWindow(new PageSession(feed, settings, updates)).Show();
    }
}
