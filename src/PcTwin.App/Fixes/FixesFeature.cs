using System.IO;
using PcTwin.App.Configuration;
using PcTwin.App.Web;

namespace PcTwin.App.Fixes;

/// <summary>Applies a repair chosen by the user, and undoes it.</summary>
internal sealed class FixesFeature(IFixTools tools, string temporaryFolder, TimeSpan confirmationDelay) : IPageFeature
{
    private Action? _undo;
    private Action? _save;
    private CancellationTokenSource? _confirmation;
    private FixState _state = FixState.None;

    public event EventHandler? Changed;

    public PageMessageType MessageType => PageMessageType.Fix;

    public object State => _state;

    public Task RunAsync(CancellationToken ct)
    {
        // A window closed before the answer means that the user did not confirm.
        ct.Register(GoBack);
        return Task.CompletedTask;
    }

    public Task? TryApply(PageRequest request, CancellationToken ct) => request switch
    {
        ApplyFixRequest apply => ApplyAsync(apply.Fix, ct),
        ConfirmFixRequest => Confirm(),
        UndoFixRequest => Undo(),
        _ => null,
    };

    private Task ApplyAsync(FixKind kind, CancellationToken ct)
    {
        if (_state.Status is FixStatus.Running or FixStatus.WaitingForConfirmation)
        {
            return Task.CompletedTask;
        }

        _undo = null;
        return kind switch
        {
            FixKind.RefreshRate => RaiseRefreshRateAsync(ct),
            FixKind.PowerPlan => LeavePowerSaver(),
            FixKind.TemporaryFiles => DeleteTemporaryFilesAsync(ct),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown repair."),
        };
    }

    private async Task RaiseRefreshRateAsync(CancellationToken ct)
    {
        var screens = tools.ReadSlowScreens()
            .Where(screen => tools.SetHertz(screen.Screen, screen.HighestHertz, isSaved: false))
            .ToList();
        if (screens.Count == 0)
        {
            SetState(new FixState(FixKind.RefreshRate, FixStatus.Failed, CanUndo: false, FreedBytes: null));
            return;
        }

        _undo = () => screens.ForEach(screen => tools.SetHertz(screen.Screen, screen.CurrentHertz, isSaved: true));
        _save = () => screens.ForEach(screen => tools.SetHertz(screen.Screen, screen.HighestHertz, isSaved: true));
        SetState(new FixState(FixKind.RefreshRate, FixStatus.WaitingForConfirmation, CanUndo: true, FreedBytes: null));

        using var confirmation = CancellationTokenSource.CreateLinkedTokenSource(ct);
        _confirmation = confirmation;
        try
        {
            await Task.Delay(confirmationDelay, confirmation.Token);
            GoBack();
        }
        catch (OperationCanceledException)
        {
            // The user answered, or the window is closing.
        }
        finally
        {
            _confirmation = null;
        }
    }

    private Task LeavePowerSaver()
    {
        var previous = tools.ReadPowerPlan();
        var isDone = previous is not null && tools.SetPowerPlan(PowerPlans.Balanced);
        if (isDone)
        {
            _undo = () => tools.SetPowerPlan(previous!.Value);
        }

        SetState(new FixState(FixKind.PowerPlan, isDone ? FixStatus.Done : FixStatus.Failed, isDone, FreedBytes: null));
        return Task.CompletedTask;
    }

    private async Task DeleteTemporaryFilesAsync(CancellationToken ct)
    {
        SetState(new FixState(FixKind.TemporaryFiles, FixStatus.Running, CanUndo: false, FreedBytes: null));
        long? freed = null;
        try
        {
            freed = await Task.Run(() => TemporaryFiles.DeleteOld(temporaryFolder, DateTime.UtcNow), ct);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The folder itself cannot be read.
        }

        SetState(new FixState(
            FixKind.TemporaryFiles, freed is null ? FixStatus.Failed : FixStatus.Done, CanUndo: false, freed));
    }

    private Task Confirm()
    {
        if (_state.Status == FixStatus.WaitingForConfirmation)
        {
            _save?.Invoke();
            SetState(_state with { Status = FixStatus.Done });
            _confirmation?.Cancel();
        }

        return Task.CompletedTask;
    }

    private Task Undo()
    {
        if (_undo is { } undo && _state.Status is (FixStatus.Done or FixStatus.WaitingForConfirmation))
        {
            _undo = null;
            undo();
            SetState(_state with { Status = FixStatus.Undone, CanUndo = false });
            _confirmation?.Cancel();
        }

        return Task.CompletedTask;
    }

    private void GoBack()
    {
        if (_state.Status == FixStatus.WaitingForConfirmation)
        {
            Undo();
        }
    }

    private void SetState(FixState state)
    {
        _state = state;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
