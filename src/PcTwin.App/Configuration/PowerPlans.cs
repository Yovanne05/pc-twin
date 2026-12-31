using System.Runtime.InteropServices;

namespace PcTwin.App.Configuration;

/// <summary>Power plan of Windows. Changing it needs no administrator right.</summary>
internal static class PowerPlans
{
    private const uint Success = 0;

    public static Guid PowerSaver { get; } = new("a1841308-3541-4fab-bc81-f71556f20b4a");

    public static Guid Balanced { get; } = new("381b4222-f694-41f0-9685-ff5bb260df2e");

    public static Guid? ReadActive()
    {
        if (GetActiveScheme(0, out var address) != Success)
        {
            return null;
        }

        try
        {
            return Marshal.PtrToStructure<Guid>(address);
        }
        finally
        {
            Marshal.FreeHGlobal(address);
        }
    }

    public static bool Activate(Guid plan) => SetActiveScheme(0, in plan) == Success;

    [DllImport("powrprof.dll", EntryPoint = "PowerGetActiveScheme", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern uint GetActiveScheme(nint root, out nint plan);

    [DllImport("powrprof.dll", EntryPoint = "PowerSetActiveScheme", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern uint SetActiveScheme(nint root, in Guid plan);
}
