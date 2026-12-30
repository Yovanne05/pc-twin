using System.Security.AccessControl;
using System.Security.Principal;
using PcTwin.Infrastructure;

namespace PcTwin.Service.Settings;

/// <summary>
/// Creates the data folder so that only administrators can change it (ADR-0005).
/// By default, any program can write in ProgramData, and could give orders to the service that way.
/// </summary>
internal static class DataFolderGuard
{
    private const InheritanceFlags WholeFolder = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;

    private static readonly SecurityIdentifier _administrators = new(WellKnownSidType.BuiltinAdministratorsSid, null);
    private static readonly SecurityIdentifier _system = new(WellKnownSidType.LocalSystemSid, null);
    private static readonly SecurityIdentifier _signedInUsers = new(WellKnownSidType.InteractiveSid, null);

    /// <exception cref="UnauthorizedAccessException">
    /// Not enough rights, or the folder was prepared by someone who is not an administrator.
    /// </exception>
    public static void EnsureCreated(DataPaths paths)
    {
        var folder = new DirectoryInfo(paths.Folder);
        if (!folder.Exists)
        {
            folder.Create(CreateSecurity());
            folder.Refresh();
        }

        // Also covers a folder that appeared between the two steps.
        if (folder.Attributes.HasFlag(FileAttributes.ReparsePoint) || !IsOwnedByAdministrators(folder))
        {
            throw new UnauthorizedAccessException($"{folder.FullName} was not created by an administrator.");
        }
    }

    private static bool IsOwnedByAdministrators(DirectoryInfo folder)
    {
        var owner = folder.GetAccessControl(AccessControlSections.Owner).GetOwner(typeof(SecurityIdentifier));
        return _administrators.Equals(owner) || _system.Equals(owner);
    }

    private static DirectorySecurity CreateSecurity()
    {
        var security = new DirectorySecurity();
        security.SetOwner(_administrators);
        security.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
        Allow(_administrators, FileSystemRights.FullControl);
        Allow(_system, FileSystemRights.FullControl);
        Allow(_signedInUsers, FileSystemRights.ReadAndExecute);
        return security;

        void Allow(SecurityIdentifier who, FileSystemRights rights) => security.AddAccessRule(
            new FileSystemAccessRule(who, rights, WholeFolder, PropagationFlags.None, AccessControlType.Allow));
    }
}
