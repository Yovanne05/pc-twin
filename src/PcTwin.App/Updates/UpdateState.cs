namespace PcTwin.App.Updates;

/// <summary>What the page shows about updates. Its JSON shape is locked by tests/fixtures/update-state.json.</summary>
internal sealed record UpdateState(UpdateStatus Status, string? Version)
{
    public static UpdateState None { get; } = new(UpdateStatus.None, null);
}
