namespace PcTwin.Core.Diagnostics;

/// <summary>Average temperature of the minutes spent at a given load. Band 4 goes from 40 to 50 %.</summary>
public sealed record LoadBand(int Band, double Temperature, int Minutes);
