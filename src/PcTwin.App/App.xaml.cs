using System.Windows;
using PcTwin.App.Alerts;
using PcTwin.App.Configuration;
using PcTwin.App.Diagnostics;
using PcTwin.App.Elevation;
using PcTwin.App.Settings;
using PcTwin.App.Twin;
using PcTwin.App.Updates;
using PcTwin.App.Web;
using PcTwin.Core.Alerts;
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

        var history = new HistoryReader(DataPaths.Default);
        var facts = new DiagnosticFactsFeed(new WindowsConfigurationReader(), history, TimeProvider.System);
        var feed = new TwinStateFeed(SensorPipe.Name, DiagnosticEngine.CreateDefault(), () => facts.Current);
        var program = new ElevatedServiceProgram();
        var settings = new SettingsController(
            new SettingsFile(DataPaths.Default), PreferencesFile.Default, history, program);
        var updates = new UpdateController(
            new ReleaseFeed(GitHubHttp.CreateClient()), program, AppVersion.Of(typeof(App).Assembly));
        updates.InstallerStarted += (_, _) => Shutdown();
        var trayIcon = new TrayIcon();
        Exit += (_, _) => trayIcon.Dispose();
        var alerter = new HeatAlerter(new HeatAlertPolicy(), PreferencesFile.Default, trayIcon);
        var window = new MainWindow(new PageSession(feed, facts, alerter, history, settings, updates));
        trayIcon.Opened += (_, _) => window.BringToFront();
        window.Show();
    }
}
