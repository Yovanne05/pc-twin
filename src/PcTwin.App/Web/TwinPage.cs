using System.IO;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using PcTwin.Contracts.Transport;
using PcTwin.Core.Twin;

namespace PcTwin.App.Web;

/// <summary>The web interface inside the window. Data flows one way: from the app to the page.</summary>
internal sealed class TwinPage
{
    // ".example" is a reserved domain: it can never reach a real site.
    private const string AppHost = "pctwin.example";
    private const string DevServerVariable = "PCTWIN_DEV_SERVER";

    private readonly CoreWebView2 _core;
    private readonly Uri _home;
    private TwinState _lastState = TwinState.Disconnected;

    private TwinPage(CoreWebView2 core, Uri home)
    {
        _core = core;
        _home = home;
    }

    public static async Task<TwinPage> OpenAsync(WebView2 view)
    {
        var dataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PcTwin", "WebView2");
        var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: dataFolder);
        await view.EnsureCoreWebView2Async(environment);

        var page = new TwinPage(view.CoreWebView2, FindHome());
        page.Harden();
        page.MapFiles();
        page._core.NavigationCompleted += (_, _) => page.Post();
        page._core.Navigate(page._home.AbsoluteUri);
        return page;
    }

    public void Show(TwinState state)
    {
        _lastState = state;
        Post();
    }

    private static Uri FindHome()
    {
        var devServer = IsDebugBuild
            ? Environment.GetEnvironmentVariable(DevServerVariable)
            : null;
        return Uri.TryCreate(devServer, UriKind.Absolute, out var uri) && uri.IsLoopback
            ? uri
            : new Uri($"https://{AppHost}/index.html");
    }

#if DEBUG
    private const bool IsDebugBuild = true;
#else
    private const bool IsDebugBuild = false;
#endif

    private void Post() =>
        _core.PostWebMessageAsJson(JsonSerializer.Serialize(_lastState, WireJson.Options));

    private void MapFiles()
    {
        if (_home.Host != AppHost)
        {
            return;
        }

        var folder = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        if (!Directory.Exists(folder))
        {
            throw new DirectoryNotFoundException(folder);
        }

        _core.SetVirtualHostNameToFolderMapping(AppHost, folder, CoreWebView2HostResourceAccessKind.DenyCors);
    }

    private void Harden()
    {
        var settings = _core.Settings;
        settings.AreDevToolsEnabled = IsDebugBuild;
        settings.AreDefaultContextMenusEnabled = IsDebugBuild;
        settings.AreHostObjectsAllowed = false;
        settings.IsPasswordAutosaveEnabled = false;
        settings.IsGeneralAutofillEnabled = false;
        settings.IsStatusBarEnabled = false;

        _core.NavigationStarting += (_, args) => args.Cancel = !IsHome(args.Uri);
        _core.NewWindowRequested += (_, args) => args.Handled = true;
        _core.PermissionRequested += (_, args) => args.State = CoreWebView2PermissionState.Deny;
        _core.DownloadStarting += (_, args) => args.Cancel = true;
    }

    private bool IsHome(string address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var uri)
        && Uri.Compare(uri, _home, UriComponents.SchemeAndServer, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0;
}
