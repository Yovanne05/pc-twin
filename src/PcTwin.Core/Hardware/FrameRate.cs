namespace PcTwin.Core.Hardware;

/// <summary>Images shown by one program since the previous snapshot.</summary>
public sealed record FrameRate(int ProcessId, double FramesPerSecond, double SlowestMilliseconds);
