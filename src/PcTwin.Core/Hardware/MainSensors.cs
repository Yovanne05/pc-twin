namespace PcTwin.Core.Hardware;

/// <summary>The one load that sums up a component, by its LibreHardwareMonitor name.</summary>
internal static class MainSensors
{
    public const string UsedSpace = "Used Space";

    private static readonly Dictionary<ComponentKind, string> _loads = new()
    {
        [ComponentKind.Cpu] = "CPU Total",
        [ComponentKind.Gpu] = "GPU Core",
        [ComponentKind.Memory] = "Memory",
        [ComponentKind.Storage] = UsedSpace,
    };

    public static string? LoadOf(ComponentKind component) => _loads.GetValueOrDefault(component);
}
