using PcTwin.App.Settings;
using PcTwin.App.Twin;
using PcTwin.Core.Settings;
using PcTwin.Core.Twin;

namespace PcTwin.App.Web;

/// <summary>Keeps the page up to date and applies what it asks for.</summary>
internal sealed class PageSession(TwinStateFeed feed, SettingsController settings)
{
    private static readonly TimeSpan _settingsRefresh = TimeSpan.FromSeconds(10);

    /// <summary>Runs until the window closes.</summary>
    public async Task RunAsync(TwinPage page, CancellationToken ct)
    {
        page.RequestReceived += async (_, request) => await ApplyAsync(request, ct);
        settings.Changed += (_, _) => ShowSettings(page);
        await Task.WhenAll(ShowTwinAsync(page, ct), ShowSettingsAsync(page, ct));
    }

    private async Task ShowTwinAsync(TwinPage page, CancellationToken ct)
    {
        await foreach (var state in feed.ReadAllAsync(ct))
        {
            page.Show(PageMessageType.TwinState, state);
        }
    }

    /// <summary>The date of the last record moves on its own, so the state is read again from time to time.</summary>
    private async Task ShowSettingsAsync(TwinPage page, CancellationToken ct)
    {
        using var timer = new PeriodicTimer(_settingsRefresh);
        do
        {
            ShowSettings(page);
        }
        while (await timer.WaitForNextTickAsync(ct));
    }

    private void ShowSettings(TwinPage page) => page.Show(PageMessageType.Settings, settings.Read());

    private async Task ApplyAsync(PageRequest request, CancellationToken ct)
    {
        try
        {
            await settings.ApplyAsync(new SetSettingCommand(request.Setting, request.IsEnabled), ct);
        }
        catch (OperationCanceledException)
        {
            // The window is closing.
        }
    }
}
