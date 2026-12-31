using PcTwin.App.Diagnostics;
using PcTwin.App.Settings;
using PcTwin.App.Twin;
using PcTwin.App.Updates;
using PcTwin.Core.History;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.History;

namespace PcTwin.App.Web;

/// <summary>Keeps the page up to date and applies what it asks for.</summary>
internal sealed class PageSession(
    TwinStateFeed feed,
    DiagnosticFactsFeed facts,
    IReadOnlyList<ITwinObserver> observers,
    IReadOnlyList<IPageFeature> features,
    HistoryReader history,
    SettingsController settings,
    UpdateController updates)
{
    private static readonly TimeSpan _settingsRefresh = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan _updateCheck = TimeSpan.FromDays(1);

    /// <summary>Runs until the window closes.</summary>
    public async Task RunAsync(TwinPage page, CancellationToken ct)
    {
        page.RequestReceived += async (_, request) => await ApplyAsync(page, request, ct);
        settings.Changed += (_, _) => ShowSettings(page);
        updates.Changed += (_, _) => page.Show(PageMessageType.Update, updates.State);
        foreach (var feature in features)
        {
            feature.Changed += (_, _) =>
            {
                // A feature can still save its work while the window closes, but the page is gone.
                if (!ct.IsCancellationRequested)
                {
                    page.Show(feature.MessageType, feature.State);
                }
            };
        }

        await Task.WhenAll(
        [
            ShowTwinAsync(page, ct),
            facts.RunAsync(ct),
            ShowSettingsAsync(page, ct),
            CheckUpdatesAsync(ct),
            .. features.Select(feature => feature.RunAsync(ct)),
        ]);
    }

    private async Task ShowTwinAsync(TwinPage page, CancellationToken ct)
    {
        await foreach (var state in feed.ReadAllAsync(ct))
        {
            page.Show(PageMessageType.TwinState, state);
            foreach (var observer in observers)
            {
                observer.Update(state);
            }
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

    private async Task CheckUpdatesAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(_updateCheck);
        do
        {
            await updates.CheckAsync(ct);
        }
        while (await timer.WaitForNextTickAsync(ct));
    }

    private void ShowSettings(TwinPage page) => page.Show(PageMessageType.Settings, settings.Read());

    private async Task ShowHistoryAsync(TwinPage page, HistoryRange range, CancellationToken ct) => page.Show(
        PageMessageType.History,
        await Task.Run(() => history.ReadTemperatures(range, DateTimeOffset.UtcNow), ct));

    private Task SetHeatAlertAsync(bool isEnabled)
    {
        settings.SetHeatAlert(isEnabled);
        return Task.CompletedTask;
    }

    private async Task ApplyAsync(TwinPage page, PageRequest request, CancellationToken ct)
    {
        try
        {
            await (request switch
            {
                SetSettingRequest set => settings.ApplyAsync(new SetSettingCommand(set.Setting, set.IsEnabled), ct),
                SetHeatAlertRequest set => SetHeatAlertAsync(set.IsEnabled),
                ShowHistoryRequest show => ShowHistoryAsync(page, show.Range, ct),
                InstallUpdateRequest => updates.InstallAsync(ct),
                _ => features.Select(feature => feature.TryApply(request, ct)).FirstOrDefault(task => task is not null)
                    ?? throw new InvalidOperationException($"No action for {request.GetType().Name}."),
            });
        }
        catch (OperationCanceledException)
        {
            // The window is closing.
        }
    }
}
