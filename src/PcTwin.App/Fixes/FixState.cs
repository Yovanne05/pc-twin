namespace PcTwin.App.Fixes;

/// <summary>Last repair. Its JSON shape is locked by tests/fixtures/fix-state.json.</summary>
/// <param name="Kind">Null when nothing was asked.</param>
/// <param name="Status">Where it stands.</param>
/// <param name="CanUndo">The previous setting is known.</param>
/// <param name="FreedBytes">Only for the temporary files.</param>
internal sealed record FixState(FixKind? Kind, FixStatus Status, bool CanUndo, long? FreedBytes)
{
    public static FixState None { get; } = new(null, FixStatus.Idle, CanUndo: false, FreedBytes: null);
}

internal enum FixStatus
{
    Idle,
    Running,

    /// <summary>Applied, but goes back by itself if the user does not answer: the screen may be black.</summary>
    WaitingForConfirmation,
    Done,
    Undone,
    Failed,
}
