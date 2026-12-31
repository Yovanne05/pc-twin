using Microsoft.Win32;

namespace PcTwin.App.Health;

/// <summary>
/// Reads the programs started with Windows, and turns those of the user on or off the way the Task Manager does:
/// the program stays in the list, with a mark that stops it.
/// </summary>
internal sealed class StartupPrograms(RegistryKey user, RegistryKey machine)
{
    private const string UserPrefix = "user:";
    private const string MachinePrefix = "machine:";
    private const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string Run32 = @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run";
    private const string Marks = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\";
    private const int MarkLength = 12;

    public IReadOnlyList<StartupProgram> Read() =>
    [
        .. Read(user, Run, "Run", UserPrefix)
            .Concat(Read(machine, Run, "Run", MachinePrefix))
            .Concat(Read(machine, Run32, "Run32", $"{MachinePrefix}32:"))
            .OrderBy(program => program.Name, StringComparer.CurrentCultureIgnoreCase),
    ];

    /// <summary>Only for a program of the user that is really in the list.</summary>
    public bool TrySet(string id, bool isEnabled)
    {
        if (Read().FirstOrDefault(candidate => candidate.Id == id) is not { CanChange: true } program)
        {
            return false;
        }

        // Even first byte: on. Odd: off, followed by the date.
        var mark = new byte[MarkLength];
        mark[0] = isEnabled ? (byte)2 : (byte)3;
        if (!isEnabled)
        {
            BitConverter.TryWriteBytes(mark.AsSpan(4), DateTime.UtcNow.ToFileTimeUtc());
        }

        using var marks = user.CreateSubKey(Marks + "Run");
        marks.SetValue(program.Name, mark, RegistryValueKind.Binary);
        return true;
    }

    private static List<StartupProgram> Read(RegistryKey root, string path, string marksName, string prefix)
    {
        using var programs = root.OpenSubKey(path);
        using var marks = root.OpenSubKey(Marks + marksName);
        return
        [
            .. (programs?.GetValueNames() ?? [])
                .Where(name => name.Length > 0)
                .Select(name => new StartupProgram(
                    prefix + name, name, IsOn(marks?.GetValue(name)), CanChange: prefix == UserPrefix)),
        ];
    }

    private static bool IsOn(object? mark) => mark is not byte[] { Length: > 0 } bytes || bytes[0] % 2 == 0;
}
