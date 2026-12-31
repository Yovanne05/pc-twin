namespace PcTwin.Core.Configuration;

/// <summary>How Windows and the BIOS are set up. An empty list means "not known", never "nothing wrong".</summary>
public sealed record SystemConfiguration(
    IReadOnlyList<DisplayRefreshRate> Displays,
    IReadOnlyList<MemoryModule> MemoryModules,
    IReadOnlyList<GraphicsAperture> GraphicsApertures)
{
    public static SystemConfiguration Unknown { get; } = new([], [], []);
}
