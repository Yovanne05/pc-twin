using System.Runtime.InteropServices;
using System.Text;
using PcTwin.Core.Configuration;

namespace PcTwin.App.Configuration;

/// <summary>Asks the NVIDIA driver about its cards (NVML). Empty with another brand.</summary>
internal static class NvidiaDriver
{
    private const string Library = "nvml.dll";
    private const int Success = 0;

    // nvmlClocksEventReason…
    private const ulong PowerCap = 0x04;
    private const ulong SoftwareHeat = 0x20;
    private const ulong HardwareHeat = 0x40;
    private const ulong PowerBrake = 0x80;

    public static IReadOnlyList<GraphicsCard> ReadCards()
    {
        try
        {
            if (Initialize() != Success)
            {
                return [];
            }

            try
            {
                return ReadAll();
            }
            finally
            {
                _ = Shutdown();
            }
        }
        catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException)
        {
            return [];
        }
    }

    /// <summary>Keeps the reasons that mean something for the user.</summary>
    internal static GraphicsSlowdown ToSlowdown(ulong reasons)
    {
        var slowdown = GraphicsSlowdown.None;
        slowdown |= (reasons & (SoftwareHeat | HardwareHeat)) != 0 ? GraphicsSlowdown.Heat : GraphicsSlowdown.None;
        slowdown |= (reasons & PowerCap) != 0 ? GraphicsSlowdown.PowerLimit : GraphicsSlowdown.None;
        slowdown |= (reasons & PowerBrake) != 0 ? GraphicsSlowdown.PowerSupply : GraphicsSlowdown.None;
        return slowdown;
    }

    private static List<GraphicsCard> ReadAll()
    {
        var cards = new List<GraphicsCard>();
        if (GetCount(out var count) != Success)
        {
            return cards;
        }

        for (var index = 0u; index < count; index++)
        {
            var name = new byte[96];
            if (GetHandle(index, out var card) == Success && GetName(card, name, (uint)name.Length) == Success)
            {
                cards.Add(Read(card, Encoding.UTF8.GetString(name).TrimEnd('\0')));
            }
        }

        return cards;
    }

    // An answer that the card refuses stays at zero, which no rule takes for a problem.
    private static GraphicsCard Read(nint card, string name)
    {
        var aperture = GetAperture(card, out var memory) == Success ? (long)memory.TotalBytes : 0;
        var width = GetLinkWidth(card, out var current) == Success ? (int)current : 0;
        var highestWidth = GetHighestLinkWidth(card, out var highest) == Success ? (int)highest : 0;
        var slowdown = GetClockReasons(card, out var reasons) == Success ? ToSlowdown(reasons) : GraphicsSlowdown.None;
        return new GraphicsCard(name, aperture, width, highestWidth, slowdown);
    }

    [DllImport(Library, EntryPoint = "nvmlInit_v2", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int Initialize();

    [DllImport(Library, EntryPoint = "nvmlShutdown", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int Shutdown();

    [DllImport(Library, EntryPoint = "nvmlDeviceGetCount_v2", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int GetCount(out uint count);

    [DllImport(Library, EntryPoint = "nvmlDeviceGetHandleByIndex_v2", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int GetHandle(uint index, out nint card);

    [DllImport(Library, EntryPoint = "nvmlDeviceGetName", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int GetName(nint card, [Out] byte[] name, uint length);

    [DllImport(Library, EntryPoint = "nvmlDeviceGetBAR1MemoryInfo", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int GetAperture(nint card, out Aperture aperture);

    [DllImport(Library, EntryPoint = "nvmlDeviceGetCurrPcieLinkWidth", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int GetLinkWidth(nint card, out uint width);

    [DllImport(Library, EntryPoint = "nvmlDeviceGetMaxPcieLinkWidth", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int GetHighestLinkWidth(nint card, out uint width);

    // Older name of nvmlDeviceGetCurrentClocksEventReasons, which every driver still has.
    [DllImport(Library, EntryPoint = "nvmlDeviceGetCurrentClocksThrottleReasons", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int GetClockReasons(nint card, out ulong reasons);

    /// <summary>nvmlBAR1Memory_t: total, free and used bytes.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 24)]
    private struct Aperture
    {
        [FieldOffset(0)]
        public ulong TotalBytes;
    }
}
