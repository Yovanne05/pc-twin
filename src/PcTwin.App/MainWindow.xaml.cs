using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Core;
using PcTwin.App.Twin;
using PcTwin.App.Web;

namespace PcTwin.App;

[SuppressMessage("Design", "CA1001", Justification = "WPF never disposes a window: OnClosed disposes the field.")]
public partial class MainWindow : Window
{
    private readonly TwinStateFeed _feed;
    private readonly CancellationTokenSource _closing = new();

    internal MainWindow(TwinStateFeed feed)
    {
        _feed = feed;
        InitializeComponent();
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var page = await TwinPage.OpenAsync(WebView);
            await foreach (var state in _feed.ReadAllAsync(_closing.Token))
            {
                page.Show(PageMessageType.TwinState, state);
            }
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
