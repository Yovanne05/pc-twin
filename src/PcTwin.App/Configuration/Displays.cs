using System.Runtime.InteropServices;
using System.Windows.Forms;
using PcTwin.Core.Configuration;

namespace PcTwin.App.Configuration;

/// <summary>A screen and its refresh rate. The name is the one Windows gives to its output.</summary>
internal sealed record Display(string DeviceName, DisplayRefreshRate Rate);

/// <summary>Reads and changes the refresh rate of the screens.</summary>
internal static class Displays
{
    private const int CurrentMode = -1;
    private const uint WidthHeightAndHertz = 0x80000 | 0x100000 | 0x400000;
    private const uint SaveForNextStart = 1;
    private const int Success = 0;

    public static IReadOnlyList<Display> Read() =>
        [.. Screen.AllScreens.Select(screen => Read(screen.DeviceName)).OfType<Display>()];

    /// <summary>Without <paramref name="isSaved"/>, the previous rate comes back at the next start of Windows.</summary>
    public static bool SetHertz(string deviceName, int hertz, bool isSaved)
    {
        if (TryGetMode(deviceName, CurrentMode) is not { } mode)
        {
            return false;
        }

        mode.Fields = WidthHeightAndHertz;
        mode.Hertz = (uint)hertz;
        return ChangeDisplaySettings(deviceName, ref mode, 0, isSaved ? SaveForNextStart : 0, 0) == Success;
    }

    private static Display? Read(string deviceName)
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
        return current.Hertz > 1
            ? new Display(deviceName, new DisplayRefreshRate((int)current.Hertz, (int)highest))
            : null;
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

    [DllImport("user32.dll", EntryPoint = "ChangeDisplaySettingsExW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int ChangeDisplaySettings(
        string deviceName, ref DeviceMode mode, nint window, uint flags, nint parameter);

    /// <summary>The few useful fields of DEVMODEW, at their place in the Windows structure.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 220)]
    private struct DeviceMode
    {
        [FieldOffset(68)]
        public ushort Size;

        [FieldOffset(72)]
        public uint Fields;

        [FieldOffset(172)]
        public uint Width;

        [FieldOffset(176)]
        public uint Height;

        [FieldOffset(184)]
        public uint Hertz;
    }
}
