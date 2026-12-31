namespace PcTwin.Core.Configuration;

/// <summary>How Windows and the BIOS are set up. An empty list means "not known", never "nothing wrong".</summary>
public sealed record SystemConfiguration
{
    public static SystemConfiguration Unknown { get; } = new();

    public IReadOnlyList<DisplayRefreshRate> Displays { get; init; } = [];

    public IReadOnlyList<MemoryModule> MemoryModules { get; init; } = [];

    public IReadOnlyList<GraphicsCard> GraphicsCards { get; init; } = [];

    /// <summary>Windows runs on the power plan that slows the processor down.</summary>
    public bool IsPowerSaverActive { get; init; }
}
