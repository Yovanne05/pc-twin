using LibreHardwareMonitor.Hardware;
using PcTwin.Core.Hardware;

namespace PcTwin.Service.Sensors;

internal static class SensorMapper
{
    // Some drivers list their limits next to the real measures, as if they were temperatures.
    private static readonly string[] _limitWords = ["distance", "limit", "critical", "warning", "resolution"];

    public static ComponentKind? ToComponentKind(HardwareType type) => type switch
    {
        HardwareType.Cpu => ComponentKind.Cpu,
        HardwareType.GpuNvidia or HardwareType.GpuAmd or HardwareType.GpuIntel => ComponentKind.Gpu,
        HardwareType.Memory => ComponentKind.Memory,
        HardwareType.Motherboard => ComponentKind.Motherboard,
        HardwareType.Storage => ComponentKind.Storage,
        _ => null,
    };

    public static SensorKind? ToSensorKind(SensorType type, string sensorName) => type switch
    {
        SensorType.Temperature => SensorKind.Temperature,
        SensorType.Load => SensorKind.Load,
        SensorType.Power => SensorKind.Power,
        SensorType.Fan => SensorKind.Fan,
        SensorType.Clock => SensorKind.Clock,
        // The other levels are reserves and their limits, which say nothing alone.
        SensorType.Level when sensorName == "Life" => SensorKind.Life,
        _ => null,
    };

    public static bool IsLimit(string sensorName) =>
        _limitWords.Any(word => sensorName.Contains(word, StringComparison.OrdinalIgnoreCase));
}
