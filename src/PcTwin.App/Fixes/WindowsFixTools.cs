using PcTwin.App.Configuration;

namespace PcTwin.App.Fixes;

internal sealed class WindowsFixTools : IFixTools
{
    public IReadOnlyList<(string Screen, int CurrentHertz, int HighestHertz)> ReadSlowScreens() =>
    [
        .. Displays.Read()
            .Where(display => display.Rate.CurrentHertz < display.Rate.HighestHertz)
            .Select(display => (display.DeviceName, display.Rate.CurrentHertz, display.Rate.HighestHertz)),
    ];

    public bool SetHertz(string screen, int hertz, bool isSaved) => Displays.SetHertz(screen, hertz, isSaved);

    public Guid? ReadPowerPlan() => PowerPlans.ReadActive();

    public bool SetPowerPlan(Guid plan) => PowerPlans.Activate(plan);
}
