using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Core;
using PcTwin.App.Settings;
using PcTwin.App.Twin;
using PcTwin.App.Web;
using PcTwin.Storage.Settings;

namespace PcTwin.App;

[SuppressMessage("Design", "CA1001", Justification = "WPF never disposes a window: OnClosed disposes the field.")]
public partial class MainWindow : Window
{
    private static readonly TimeSpan _settingsRefresh = TimeSpan.FromSeconds(10);

    private readonly TwinStateFeed _feed;
    private readonly SettingsController _settings;
    private readonly CancellationTokenSource _closing = new();

    internal MainWindow(TwinStateFeed feed, SettingsController settings)
    {
        _feed = feed;
        _settings = settings;
        InitializeComponent();
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var page = await TwinPage.OpenAsync(WebView);
            page.RequestReceived += OnRequest;
            _settings.Changed += (_, _) => ShowSettings(page);
            await Task.WhenAll(ShowTwinAsync(page), ShowSettingsAsync(page));
        }
        catch (OperationCanceledException)
        {
            // The window is closing.
        }
        catch (WebView2RuntimeNotFoundException)
        {
            ShowError("Le composant WebView2 de Microsoft Edge est absent. Installe-le, puis relance PC Twin.");
        }
        catch (DirectoryNotFoundException)
        {
            ShowError("L'interface n'est pas compilée. Lance « pnpm build » dans le dossier web, puis recompile l'application.");
        }
    }

    private async Task ShowTwinAsync(TwinPage page)
    {
        await foreach (var state in _feed.ReadAllAsync(_closing.Token))
        {
            page.Show(PageMessageType.TwinState, state);
        }
    }

    /// <summary>The date of the last record moves on its own, so the state is read again from time to time.</summary>
    private async Task ShowSettingsAsync(TwinPage page)
    {
        using var timer = new PeriodicTimer(_settingsRefresh);
        do
        {
            ShowSettings(page);
        }
        while (await timer.WaitForNextTickAsync(_closing.Token));
    }

    private void ShowSettings(TwinPage page) => page.Show(PageMessageType.Settings, _settings.Read());

    private async void OnRequest(object? sender, PageRequest request)
    {
        try
        {
            await _settings.ApplyAsync(new SetSettingCommand(request.Setting, request.IsEnabled), _closing.Token);
        }
        catch (OperationCanceledException)
        {
            // The window is closing.
        }
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _closing.Cancel();
        _closing.Dispose();
    }

    private void ShowError(string message)
    {
        WebView.Visibility = Visibility.Collapsed;
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }
}
