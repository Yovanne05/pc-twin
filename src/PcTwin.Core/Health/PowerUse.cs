namespace PcTwin.Core.Health;

/// <summary>Highest use seen in the history, compared with what the power supply can give.</summary>
public sealed record PowerUse(int PeakWatts, int SupplyWatts)
{
    /// <summary>Motherboard, memory, drives and fans, which have no power sensor.</summary>
    public const int OtherPartsWatts = 75;
}
