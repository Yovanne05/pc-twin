using System.Runtime.InteropServices;
using System.Text;
using PcTwin.Core.Configuration;

namespace PcTwin.App.Configuration;

/// <summary>Asks the NVIDIA driver how much graphics memory is open to the processor. Empty with another brand.</summary>
internal static class NvidiaCards
{
    private const string Library = "nvml.dll";
    private const int Success = 0;

    public static IReadOnlyList<GraphicsAperture> ReadApertures()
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

    private static List<GraphicsAperture> ReadAll()
    {
        var apertures = new List<GraphicsAperture>();
        if (GetCount(out var count) != Success)
        {
            return apertures;
        }

        for (var index = 0u; index < count; index++)
        {
            var name = new byte[96];
            if (GetHandle(index, out var card) == Success
                && GetName(card, name, (uint)name.Length) == Success
                && GetAperture(card, out var aperture) == Success)
            {
                apertures.Add(new GraphicsAperture(
                    Encoding.UTF8.GetString(name).TrimEnd('\0'), (long)aperture.TotalBytes));
            }
        }

        return apertures;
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

    /// <summary>nvmlBAR1Memory_t: total, free and used bytes.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 24)]
    private struct Aperture
    {
        [FieldOffset(0)]
        public ulong TotalBytes;
    }
}
