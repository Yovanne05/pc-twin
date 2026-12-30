using System.IO;
using System.Net.Http;
using PcTwin.App.Elevation;
using PcTwin.Core.Updates;
using PcTwin.Infrastructure.Updates;

namespace PcTwin.App.Updates;

/// <summary>Looks for a newer version and asks the service program to install it.</summary>
internal sealed class UpdateController(ReleaseFeed feed, IServiceProgram program, Version current)
{
    public event EventHandler? Changed;

    /// <summary>The installer is waiting for the app to close.</summary>
    public event EventHandler? InstallerStarted;

    public UpdateState State { get; private set; } = UpdateState.None;

    public async Task CheckAsync(CancellationToken ct)
    {
        // A developer updates with Git.
        if (!program.IsInstalled || State.Status == UpdateStatus.Installing)
        {
            return;
        }

        try
        {
            var release = await feed.FindUpdateAsync(current, ct);
            if (release is not null && State.Status != UpdateStatus.Installing)
            {
                SetState(new UpdateState(UpdateStatus.Available, release.Version.ToString()));
            }
        }
        catch (Exception exception) when (!ct.IsCancellationRequested
            && (exception is HttpRequestException or OperationCanceledException or IOException or InvalidDataException))
        {
            // No network, or GitHub is down: the next check will tell.
        }
    }

    public async Task InstallAsync(CancellationToken ct)
    {
        if (State.Status is UpdateStatus.None or UpdateStatus.Installing)
        {
            return;
        }

        SetState(State with { Status = UpdateStatus.Installing });
        var result = ProgramResult.Failed;
        try
        {
            result = await program.RunAsync(UpdateCommand.Arguments, ct);
        }
        finally
        {
            if (result != ProgramResult.Done)
            {
                SetState(State with
                {
                    Status = result == ProgramResult.Cancelled ? UpdateStatus.Cancelled : UpdateStatus.Failed,
                });
            }
        }

        if (result == ProgramResult.Done)
        {
            InstallerStarted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void SetState(UpdateState state)
    {
        State = state;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
