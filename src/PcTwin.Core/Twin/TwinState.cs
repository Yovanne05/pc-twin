using PcTwin.Core.Diagnostics;
using PcTwin.Core.Hardware;

namespace PcTwin.Core.Twin;

/// <summary>Everything the interface needs to draw the PC. Its JSON shape is locked by tests/fixtures/twin-state.json.</summary>
public sealed record TwinState(
    ConnectionStatus Status,
    HardwareSnapshot? Snapshot,
    IReadOnlyList<Finding> Findings)
{
    public static TwinState Disconnected { get; } = new(ConnectionStatus.Disconnected, null, []);

    public static TwinState From(HardwareSnapshot snapshot, DiagnosticFacts facts, DiagnosticEngine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);
        return new TwinState(ConnectionStatus.Connected, snapshot, engine.Analyze(snapshot, facts));
    }
}
