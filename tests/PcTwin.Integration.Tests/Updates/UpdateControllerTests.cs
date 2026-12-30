using PcTwin.App.Elevation;
using PcTwin.App.Updates;
using PcTwin.Infrastructure.Updates;
using PcTwin.Integration.Tests.Support;

namespace PcTwin.Integration.Tests.Updates;

public sealed class UpdateControllerTests : IDisposable
{
    private readonly FakeGitHub _gitHub = new();
    private readonly HttpClient _http;

    public UpdateControllerTests() => _http = _gitHub.CreateClient();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose()
    {
        _http.Dispose();
        _gitHub.Dispose();
    }

    [Fact]
    public async Task InstallAsync_UserAccepts_AsksTheAppToClose()
    {
        var program = new FakeServiceProgram(() => ProgramResult.Done);
        var controller = Create(program);
        var closeCount = 0;
        controller.InstallerStarted += (_, _) => closeCount++;

        await controller.CheckAsync(Ct);
        Assert.Equal(new UpdateState(UpdateStatus.Available, "0.3.0"), controller.State);
        await controller.InstallAsync(Ct);

        Assert.Equal(1, closeCount);
        Assert.Equal(["update"], program.LastArguments);
    }

    [Theory]
    [InlineData(ProgramResult.Cancelled, UpdateStatus.Cancelled)]
    [InlineData(ProgramResult.Failed, UpdateStatus.Failed)]
    internal async Task InstallAsync_NotDone_KeepsTheAppOpenAndCanBeRetried(ProgramResult result, UpdateStatus expected)
    {
        var program = new FakeServiceProgram(() => result);
        var controller = Create(program);
        controller.InstallerStarted += (_, _) => Assert.Fail("The app must stay open.");
        await controller.CheckAsync(Ct);

        await controller.InstallAsync(Ct);
        await controller.InstallAsync(Ct);

        Assert.Equal(new UpdateState(expected, "0.3.0"), controller.State);
        Assert.Equal(2, program.CallCount);
    }

    [Fact]
    public async Task InstallAsync_NoKnownUpdate_IsIgnored()
    {
        var program = new FakeServiceProgram(() => ProgramResult.Done);

        await Create(program).InstallAsync(Ct);

        Assert.Equal(0, program.CallCount);
    }

    [Fact]
    public async Task CheckAsync_NotInstalled_NeverOffersAnUpdate()
    {
        var controller = Create(new FakeServiceProgram(() => ProgramResult.Done) { IsInstalled = false });

        await controller.CheckAsync(Ct);

        Assert.Equal(UpdateState.None, controller.State);
    }

    [Fact]
    public async Task CheckAsync_NoNetwork_StaysQuiet()
    {
        using var offline = new FakeGitHub { IsOffline = true };
        using var http = offline.CreateClient();
        var controller = new UpdateController(
            new ReleaseFeed(http), new FakeServiceProgram(() => ProgramResult.Done), new Version(0, 2, 0));

        await controller.CheckAsync(Ct);

        Assert.Equal(UpdateState.None, controller.State);
    }

    private UpdateController Create(IServiceProgram program) =>
        new(new ReleaseFeed(_http), program, new Version(0, 2, 0));
}
