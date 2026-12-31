using System.Globalization;
using System.Management;
using System.Runtime.InteropServices;
using PcTwin.Core.Configuration;

namespace PcTwin.App.Configuration;

/// <summary>Asks Windows for the memory sticks.</summary>
internal static class MemoryModules
{
    public static IReadOnlyList<MemoryModule> Read()
    {
        try
        {
            // The serial number is not read: nobody needs it.
            using var searcher = new ManagementObjectSearcher(
                "SELECT PartNumber, Speed, ConfiguredClockSpeed FROM Win32_PhysicalMemory");
            using var modules = searcher.Get();
            return [.. modules.Cast<ManagementBaseObject>().Select(ToModule)];
        }
        catch (Exception exception) when (
            exception is ManagementException or COMException or UnauthorizedAccessException)
        {
            // Without the answer of Windows, the rule simply stays quiet.
            return [];
        }
    }

    private static MemoryModule ToModule(ManagementBaseObject module)
    {
        using (module)
        {
            return new MemoryModule(
                (module["PartNumber"] as string)?.Trim() ?? "",
                ToInt(module["Speed"]),
                ToInt(module["ConfiguredClockSpeed"]));
        }
    }

    // Null when the motherboard does not say.
    private static int ToInt(object? value) => Convert.ToInt32(value, CultureInfo.InvariantCulture);
}
