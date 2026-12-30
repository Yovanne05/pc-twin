using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;

namespace PcTwin.Service.Streaming;

/// <summary>
/// Creates the pipe between the elevated service and the app (ADR-0002).
/// It is write-only for the service: a client has no way to send it anything.
/// </summary>
internal static class SensorPipeFactory
{
    public static NamedPipeServerStream Create(string name) => NamedPipeServerStreamAcl.Create(
        name,
        PipeDirection.Out,
        maxNumberOfServerInstances: 1,
        PipeTransmissionMode.Byte,
        // FirstPipeInstance: fail if another program already took the name.
        PipeOptions.Asynchronous | PipeOptions.FirstPipeInstance,
        inBufferSize: 0,
        outBufferSize: 0,
        CreateSecurity());

    private static PipeSecurity CreateSecurity()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var owner = identity.User ?? throw new InvalidOperationException("The current process has no user.");

        var security = new PipeSecurity();
        security.AddAccessRule(new PipeAccessRule(owner, PipeAccessRights.FullControl, AccessControlType.Allow));
        security.AddAccessRule(new PipeAccessRule(
            new SecurityIdentifier(WellKnownSidType.InteractiveSid, null),
            PipeAccessRights.Read | PipeAccessRights.Synchronize,
            AccessControlType.Allow));
        security.AddAccessRule(new PipeAccessRule(
            new SecurityIdentifier(WellKnownSidType.NetworkSid, null),
            PipeAccessRights.FullControl,
            AccessControlType.Deny));
        return security;
    }
}
