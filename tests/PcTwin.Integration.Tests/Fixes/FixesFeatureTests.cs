using PcTwin.App.Configuration;
using PcTwin.App.Fixes;
using PcTwin.App.Web;
using PcTwin.Integration.Tests.Support;

namespace PcTwin.Integration.Tests.Fixes;

public sealed class FixesFeatureTests : IDisposable
{
    private readonly TemporaryData _data = new();
    private readonly FakeTools _tools = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose() => _data.Dispose();

    [Fact]
    public async Task RefreshRate_NoAnswer_GoesBackByItself()
    {
        var feature = Create(TimeSpan.FromMilliseconds(50));

        await feature.TryApply(new ApplyFixRequest(FixKind.RefreshRate), Ct)!;

        Assert.Equal(["DISPLAY1 240", "DISPLAY1 60 saved"], _tools.Changes);
        Assert.Equal(FixStatus.Undone, Read(feature).Status);
    }

    [Fact]
    public async Task RefreshRate_Confirmed_IsSavedAndCanStillBeUndone()
    {
        var feature = Create(TimeSpan.FromMinutes(1));
        var applying = feature.TryApply(new ApplyFixRequest(FixKind.RefreshRate), Ct)!;
        Assert.Equal(FixStatus.WaitingForConfirmation, Read(feature).Status);

        await feature.TryApply(new ConfirmFixRequest(), Ct)!;
        await applying;
        Assert.Equal(["DISPLAY1 240", "DISPLAY1 240 saved"], _tools.Changes);
        Assert.Equal((FixStatus.Done, true), (Read(feature).Status, Read(feature).CanUndo));

        await feature.TryApply(new UndoFixRequest(), Ct)!;
        Assert.Equal("DISPLAY1 60 saved", _tools.Changes[^1]);
        Assert.Equal((FixStatus.Undone, false), (Read(feature).Status, Read(feature).CanUndo));
    }

    [Fact]
    public async Task RefreshRate_WindowClosedBeforeTheAnswer_GoesBack()
    {
        using var closing = new CancellationTokenSource();
        var feature = Create(TimeSpan.FromMinutes(1));
        await feature.RunAsync(closing.Token);
        var applying = feature.TryApply(new ApplyFixRequest(FixKind.RefreshRate), closing.Token)!;

        await closing.CancelAsync();
        await applying;

        Assert.Equal("DISPLAY1 60 saved", _tools.Changes[^1]);
    }

    [Fact]
    public async Task PowerPlan_Undone_GivesThePreviousPlanBack()
    {
        var previous = _tools.Plan;
        var feature = Create(TimeSpan.Zero);

        await feature.TryApply(new ApplyFixRequest(FixKind.PowerPlan), Ct)!;
        Assert.Equal(PowerPlans.Balanced, _tools.Plan);

        await feature.TryApply(new UndoFixRequest(), Ct)!;
        Assert.Equal(previous, _tools.Plan);
    }

    [Fact]
    public async Task TemporaryFiles_OnlyTheOldOnes_AreDeleted()
    {
        var old = CreateFile("old.tmp", ageInDays: 30);
        var recent = CreateFile("recent.tmp", ageInDays: 1);
        var locked = CreateFile("locked.tmp", ageInDays: 30);
        var feature = Create(TimeSpan.Zero);

        using (new FileStream(locked, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            await feature.TryApply(new ApplyFixRequest(FixKind.TemporaryFiles), Ct)!;
        }

        Assert.Equal((false, true, true), (File.Exists(old), File.Exists(recent), File.Exists(locked)));
        Assert.Equal((FixStatus.Done, 1000L, false), (Read(feature).Status, Read(feature).FreedBytes, Read(feature).CanUndo));
    }

    [Fact]
    public void TemporaryFiles_LinkToAnotherFolder_IsNotFollowed()
    {
        Assert.SkipUnless(Environment.IsPrivilegedProcess, "Creating a link needs administrator rights: runs on the CI.");
        using var documents = new TemporaryData();
        var precious = CreateFile("precious.txt", ageInDays: 30, documents.Paths.Folder);
        Directory.CreateSymbolicLink(Path.Combine(_data.Paths.Folder, "link"), documents.Paths.Folder);

        Assert.Equal(0, TemporaryFiles.DeleteOld(_data.Paths.Folder, DateTime.UtcNow));
        Assert.True(File.Exists(precious));

        Directory.Delete(Path.Combine(_data.Paths.Folder, "link"));
    }

    private static FixState Read(FixesFeature feature) => Assert.IsType<FixState>(feature.State);

    private FixesFeature Create(TimeSpan delay) => new(_tools, _data.Paths.Folder, delay);

    private string CreateFile(string name, int ageInDays, string? folder = null)
    {
        var path = Path.Combine(folder ?? _data.Paths.Folder, name);
        File.WriteAllBytes(path, new byte[1000]);
        File.SetCreationTimeUtc(path, DateTime.UtcNow.AddDays(-ageInDays));
        File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddDays(-ageInDays));
        return path;
    }

    private sealed class FakeTools : IFixTools
    {
        public List<string> Changes { get; } = [];

        public Guid Plan { get; private set; } = PowerPlans.PowerSaver;

        public IReadOnlyList<(string Screen, int CurrentHertz, int HighestHertz)> ReadSlowScreens() => [("DISPLAY1", 60, 240)];

        public bool SetHertz(string screen, int hertz, bool isSaved)
        {
            Changes.Add($"{screen} {hertz}{(isSaved ? " saved" : "")}");
            return true;
        }

        public Guid? ReadPowerPlan() => Plan;

        public bool SetPowerPlan(Guid plan)
        {
            Plan = plan;
            return true;
        }
    }
}
