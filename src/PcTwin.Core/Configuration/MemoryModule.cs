namespace PcTwin.Core.Configuration;

/// <summary>One memory stick. Speeds are in MT/s, 0 when unknown.</summary>
public sealed record MemoryModule(string PartNumber, int ReportedSpeed, int ConfiguredSpeed)
{
    /// <summary>
    /// Speed printed on the box. Without XMP, many motherboards only report the basic speed:
    /// the part number is then the only trace of the real one.
    /// </summary>
    public int RatedSpeed => Math.Max(ReportedSpeed, MemoryPartNumber.FindSpeed(PartNumber) ?? 0);
}
