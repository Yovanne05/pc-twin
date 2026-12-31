using Microsoft.Win32;
using PcTwin.App.Health;

namespace PcTwin.Integration.Tests.Health;

public sealed class WindowsHealthTests : IDisposable
{
    private const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";

    // Real registry, in a key of its own: the programs of this PC are never touched.
    private readonly string _path = $@"Software\PcTwin.Tests.{Guid.NewGuid():N}";
    private readonly RegistryKey _root;

    public WindowsHealthTests() => _root = Registry.CurrentUser.CreateSubKey(_path);

    public void Dispose()
    {
        _root.Dispose();
        Registry.CurrentUser.DeleteSubKeyTree(_path);
    }

    [Fact]
    public void Read_EventLog_AcceptsTheQuestions()
    {
        var since = DateTimeOffset.UtcNow.AddDays(-30);

        Assert.All(new WindowsEventLog().Read(since), incident => Assert.True(incident.At >= since));
    }

    [Fact]
    public void TrySet_ProgramOfTheUser_IsTurnedOffThenOn()
    {
        using var user = _root.CreateSubKey("user");
        using var machine = _root.CreateSubKey("machine");
        Add(user, "Discord");
        Add(machine, "Driver");
        var programs = new StartupPrograms(user, machine);

        Assert.True(programs.TrySet("user:Discord", isEnabled: false));
        Assert.Equal(
            [new StartupProgram("user:Discord", "Discord", false, true), new StartupProgram("machine:Driver", "Driver", true, false)],
            programs.Read());

        Assert.True(programs.TrySet("user:Discord", isEnabled: true));
        Assert.True(programs.Read()[0].IsEnabled);
    }

    [Theory]
    [InlineData("machine:Driver")]
    [InlineData("user:Unknown")]
    [InlineData("")]
    public void TrySet_AnythingElse_IsRefused(string id)
    {
        using var user = _root.CreateSubKey("user");
        using var machine = _root.CreateSubKey("machine");
        Add(machine, "Driver");

        Assert.False(new StartupPrograms(user, machine).TrySet(id, isEnabled: false));
    }

    private static void Add(RegistryKey root, string name)
    {
        using var run = root.CreateSubKey(Run);
        run.SetValue(name, @"C:\program.exe");
    }
}
