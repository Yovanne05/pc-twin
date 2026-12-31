using PcTwin.Core.Configuration;

namespace PcTwin.App.Configuration;

/// <summary>Reads the configuration of this PC, without administrator rights.</summary>
internal sealed class WindowsConfigurationReader : ISystemConfigurationReader
{
    // Only changes in the BIOS, so with a restart.
    private readonly Lazy<IReadOnlyList<MemoryModule>> _memoryModules = new(MemoryModules.Read);

    public SystemConfiguration Read() => new()
    {
        Displays = [.. Displays.Read().Select(display => display.Rate)],
        MemoryModules = _memoryModules.Value,
        GraphicsCards = NvidiaDriver.ReadCards(),
        IsPowerSaverActive = PowerPlans.ReadActive() == PowerPlans.PowerSaver,
    };
}
