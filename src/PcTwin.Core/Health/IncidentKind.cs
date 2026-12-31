namespace PcTwin.Core.Health;

public enum IncidentKind
{
    /// <summary>The PC stopped without shutting down: power cut, freeze, or a long press on the button.</summary>
    UnexpectedShutdown,
    BlueScreen,

    /// <summary>The processor, the memory or a card reported an error.</summary>
    HardwareError,

    /// <summary>The graphics driver crashed and came back.</summary>
    DisplayDriverReset,

    /// <summary>A drive could not read or write.</summary>
    DiskError,
}
