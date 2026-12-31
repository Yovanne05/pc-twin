using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Core;
using PcTwin.App.Web;

namespace PcTwin.App;

[SuppressMessage("Design", "CA1001", Justification = "WPF never disposes a window: OnClosed disposes the field.")]
public partial class MainWindow : Window
{
    private readonly PageSession _session;
    private readonly CancellationTokenSource _closing = new();

    internal MainWindow(PageSession session)
    {
        _session = session;
        InitializeComponent();
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    public void BringToFront()
    {
        if (WindowState == WindowState.Minimized)
        {
            WindowState = WindowState.Normal;
        }

        Activate();
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var page = await TwinPage.OpenAsync(WebView);
            await _session.RunAsync(page, _closing.Token);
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
