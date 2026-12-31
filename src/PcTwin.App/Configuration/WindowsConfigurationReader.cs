using PcTwin.Core.Configuration;

namespace PcTwin.App.Configuration;

/// <summary>Reads the configuration of this PC, without administrator rights.</summary>
internal sealed class WindowsConfigurationReader : ISystemConfigurationReader
{
    // Both only change in the BIOS, so with a restart.
    private readonly Lazy<IReadOnlyList<MemoryModule>> _memoryModules = new(MemoryModules.Read);
    private readonly Lazy<IReadOnlyList<GraphicsAperture>> _graphicsApertures = new(NvidiaCards.ReadApertures);

    public SystemConfiguration Read() => new(Displays.Read(), _memoryModules.Value, _graphicsApertures.Value);
}
