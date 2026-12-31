namespace PcTwin.Core.Configuration;

/// <summary>Refresh rate of a screen, and the highest one it accepts at the same resolution.</summary>
public sealed record DisplayRefreshRate(int CurrentHertz, int HighestHertz);
