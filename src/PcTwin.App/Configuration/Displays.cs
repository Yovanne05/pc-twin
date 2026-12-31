using System.Runtime.InteropServices;
using System.Windows.Forms;
using PcTwin.Core.Configuration;

namespace PcTwin.App.Configuration;

/// <summary>Asks Windows for the refresh rate of each screen.</summary>
internal static class Displays
{
    private const int CurrentMode = -1;

    public static IReadOnlyList<DisplayRefreshRate> Read() =>
        [.. Screen.AllScreens.Select(screen => Read(screen.DeviceName)).OfType<DisplayRefreshRate>()];

    private static DisplayRefreshRate? Read(string deviceName)
    {
        if (TryGetMode(deviceName, CurrentMode) is not { } current)
        {
            return null;
        }

        var highest = current.Hertz;
        for (var index = 0; TryGetMode(deviceName, index) is { } mode; index++)
        {
            if (mode.Width == current.Width && mode.Height == current.Height)
            {
                highest = Math.Max(highest, mode.Hertz);
            }
        }

        // 0 and 1 mean "default rate of the screen".
        return current.Hertz > 1 ? new DisplayRefreshRate((int)current.Hertz, (int)highest) : null;
    }

    private static DeviceMode? TryGetMode(string deviceName, int index)
    {
        var mode = new DeviceMode { Size = (ushort)Marshal.SizeOf<DeviceMode>() };
        return EnumDisplaySettings(deviceName, index, ref mode) ? mode : null;
    }

    [DllImport("user32.dll", EntryPoint = "EnumDisplaySettingsW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumDisplaySettings(string deviceName, int modeIndex, ref DeviceMode mode);

    /// <summary>The few useful fields of DEVMODEW, at their place in the Windows structure.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 220)]
    private struct DeviceMode
    {
        [FieldOffset(68)]
        public ushort Size;

        [FieldOffset(172)]
        public uint Width;

        [FieldOffset(176)]
        public uint Height;

        [FieldOffset(184)]
        public uint Hertz;
    }
}
