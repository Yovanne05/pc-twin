using PcTwin.Infrastructure.Updates;
using PcTwin.Integration.Tests.Support;
using PcTwin.Service.Updates;

namespace PcTwin.Integration.Tests.Updates;

/// <summary>Real files; only GitHub and the start of the installer are fake.</summary>
public sealed class UpdateInstallerTests : IDisposable
{
    private readonly TemporaryData _data = new();
    private readonly List<string> _started = [];

    public void Dispose() => _data.Dispose();

    [Fact]
    public async Task RunAsync_NewerVersion_StartsThePublishedInstaller()
    {
        using var gitHub = new FakeGitHub();

        Assert.Equal(0, await RunAsync(gitHub));

        var installer = Assert.Single(_started);
        Assert.StartsWith(_data.Paths.Updates, installer, StringComparison.Ordinal);
        Assert.Equal(gitHub.Installer, await File.ReadAllBytesAsync(installer, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task RunAsync_InstallerDifferentFromThePublishedOne_IsDeletedAndNeverStarted()
    {
        using var gitHub = new FakeGitHub { Digest = $"sha256:{new string('0', 64)}" };

        Assert.Equal(1, await RunAsync(gitHub));

        Assert.Empty(_started);
        Assert.Empty(Directory.EnumerateFiles(_data.Paths.Updates));
    }

    [Fact]
    public async Task RunAsync_NothingNewer_StartsNothing()
    {
        using var gitHub = new FakeGitHub { Tag = "v0.2.0" };

        Assert.Equal(1, await RunAsync(gitHub));
        Assert.Empty(_started);
    }

    [Fact]
    public async Task RunAsync_FolderPreparedByAUser_StartsNothing()
    {
        using var gitHub = new FakeGitHub();

        Assert.Equal(1, await RunAsync(gitHub, () => throw new UnauthorizedAccessException()));
        Assert.Empty(_started);
    }

    [Fact]
    public async Task RunAsync_NoNetwork_StartsNothing()
    {
        using var gitHub = new FakeGitHub { IsOffline = true };

        Assert.Equal(1, await RunAsync(gitHub));
        Assert.Empty(_started);
    }

    private async Task<int> RunAsync(FakeGitHub gitHub, Action? prepareFolder = null)
    {
        using var http = gitHub.CreateClient();
        var options = new UpdateInstallerOptions
        {
            PrepareFolder = prepareFolder ?? (() => { }),
            StartInstaller = _started.Add,
        };
        return await new UpdateInstaller(new ReleaseFeed(http), new InstallerDownload(http), options)
            .RunAsync(_data.Paths, new Version(0, 2, 0), TextWriter.Null);
    }
}
