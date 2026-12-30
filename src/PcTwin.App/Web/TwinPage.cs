using System.IO;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using PcTwin.Infrastructure.Transport;

namespace PcTwin.App.Web;

/// <summary>
/// The web interface inside the window. The app sends it states; it can only answer with a <see cref="PageRequest"/>.
/// </summary>
internal sealed class TwinPage
{
    // ".example" is a reserved domain: it can never reach a real site.
    private const string AppHost = "pctwin.example";
    private const string DevServerVariable = "PCTWIN_DEV_SERVER";

    private readonly CoreWebView2 _core;
    private readonly Uri _home;
    private readonly Dictionary<PageMessageType, object> _lastPayloads = [];

    private TwinPage(CoreWebView2 core, Uri home)
    {
        _core = core;
        _home = home;
    }

    public event EventHandler<PageRequest>? RequestReceived;

    public static async Task<TwinPage> OpenAsync(WebView2 view)
    {
        var dataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PcTwin", "WebView2");
        var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: dataFolder);
        await view.EnsureCoreWebView2Async(environment);

        var page = new TwinPage(view.CoreWebView2, FindHome());
        page.Harden();
        page.MapFiles();
        page._core.NavigationCompleted += (_, _) => page.PostAll();
        page._core.WebMessageReceived += page.OnMessage;
        page._core.Navigate(page._home.AbsoluteUri);
        return page;
    }

    public void Show(PageMessageType type, object payload)
    {
        _lastPayloads[type] = payload;
        Post(type, payload);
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

    /// <summary>A page that has just loaded missed the previous messages.</summary>
    private void PostAll()
    {
        foreach (var (type, payload) in _lastPayloads)
        {
            Post(type, payload);
        }
    }

    private void Post(PageMessageType type, object payload) =>
        _core.PostWebMessageAsJson(JsonSerializer.Serialize(new PageMessage(type, payload), WireJson.Options));

    private void OnMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs args)
    {
        if (IsHome(args.Source) && PageRequest.TryParse(args.WebMessageAsJson) is { } request)
        {
            RequestReceived?.Invoke(this, request);
        }
    }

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
