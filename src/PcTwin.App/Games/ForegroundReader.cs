using System.Diagnostics;
using System.Runtime.InteropServices;
using PcTwin.Core.Games;

namespace PcTwin.App.Games;

/// <summary>Asks Windows which program is in front. The program itself is never opened: anti-cheats do not like it.</summary>
internal sealed class ForegroundReader : IForegroundReader
{
    private const uint NearestScreen = 2;

    // The desktop also fills the screen.
    private static readonly string[] _notGames = ["explorer", "LockApp", "PcTwin.App"];

    private ForegroundProgram? _last;

    public ForegroundProgram? Read()
    {
        var window = GetForegroundWindow();
        if (window == 0 || GetWindowThreadProcessId(window, out var processId) == 0)
        {
            return null;
        }

        var name = _last?.ProcessId == (int)processId ? _last.Name : FindName((int)processId);
        _last = name is null || _notGames.Contains(name, StringComparer.OrdinalIgnoreCase)
            ? null
            : new ForegroundProgram((int)processId, name, FillsTheScreen(window));
        return _last;
    }

    private static string? FindName(int processId)
    {
        try
        {
            // Read from the list of Windows, without a handle on the program.
            using var process = Process.GetProcessById(processId);
            return process.ProcessName;
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            // It has just closed.
            return null;
        }
    }

    private static bool FillsTheScreen(nint window)
    {
        var screen = new ScreenInfo { Size = (uint)Marshal.SizeOf<ScreenInfo>() };
        return GetWindowRect(window, out var area)
            && GetMonitorInfo(MonitorFromWindow(window, NearestScreen), ref screen)
            && area.Left <= screen.Area.Left
            && area.Top <= screen.Area.Top
            && area.Right >= screen.Area.Right
            && area.Bottom >= screen.Area.Bottom;
    }

    [DllImport("user32.dll", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern nint GetForegroundWindow();

    [DllImport("user32.dll", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern uint GetWindowThreadProcessId(nint window, out uint processId);

    [DllImport("user32.dll", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(nint window, out Area area);

    [DllImport("user32.dll", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern nint MonitorFromWindow(nint window, uint flags);

    [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMonitorInfo(nint screen, ref ScreenInfo info);

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    private struct Area
    {
        [FieldOffset(0)]
        public int Left;

        [FieldOffset(4)]
        public int Top;

        [FieldOffset(8)]
        public int Right;

        [FieldOffset(12)]
        public int Bottom;
    }

    /// <summary>MONITORINFO: its size, the whole screen, then the part without the taskbar.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 40)]
    private struct ScreenInfo
    {
        [FieldOffset(0)]
        public uint Size;

        [FieldOffset(4)]
        public Area Area;
    }
}
