namespace PcTwin.Contracts.Hardware;

/// <summary>State of every component at a given instant.</summary>
public sealed record HardwareSnapshot(
    int ProtocolVersion,
    DateTimeOffset CapturedAt,
    IReadOnlyList<HardwareComponent> Components)
{
    /// <summary>Incremented only on a breaking change of the message.</summary>
    public const int CurrentProtocolVersion = 1;
}
