using System.Security.AccessControl;
using System.Security.Principal;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure;
using PcTwin.Infrastructure.Settings;
using PcTwin.Integration.Tests.Support;
using PcTwin.Service.Settings;

namespace PcTwin.Integration.Tests.Settings;

public class DataFolderGuardTests
{
    private static DataPaths NewPaths() =>
        new(Path.Combine(Path.GetTempPath(), $"PcTwin.Tests.{Guid.NewGuid():N}"));

    [Fact]
    public void EnsureCreated_FolderPreparedByAUser_IsRefused()
    {
        Assert.SkipWhen(Environment.IsPrivilegedProcess, "An administrator owns what it creates.");
        using var data = new TemporaryData();

        Assert.Throws<UnauthorizedAccessException>(() => DataFolderGuard.EnsureCreated(data.Paths));
        Assert.Equal(1, SettingsCommandLine.Run(
            new SetSettingCommand(ServiceSetting.History, true), data.Paths, TextWriter.Null));
        Assert.False(File.Exists(data.Paths.Settings));
    }

    [Fact]
    public void Run_Administrator_WritesASettingThatUsersCanOnlyRead()
    {
        Assert.SkipUnless(Environment.IsPrivilegedProcess, "Needs administrator rights: runs on the CI.");
        var paths = NewPaths();
        try
        {
            Assert.Equal(0, SettingsCommandLine.Run(
                new SetSettingCommand(ServiceSetting.History, true), paths, TextWriter.Null));

            Assert.True(new SettingsFile(paths).Read().IsHistoryEnabled);
            var rules = new FileInfo(paths.Settings).GetAccessControl()
                .GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier))
                .Cast<FileSystemAccessRule>();
            var writers = rules
                .Where(rule => (rule.FileSystemRights & FileSystemRights.Write) == FileSystemRights.Write)
                .Select(rule => rule.IdentityReference.Value)
                .Order();
            // Administrators and Windows itself.
            Assert.Equal(["S-1-5-18", "S-1-5-32-544"], writers);
        }
        finally
        {
            Directory.Delete(paths.Folder, recursive: true);
        }
    }
}
