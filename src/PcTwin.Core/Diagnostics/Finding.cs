namespace PcTwin.Core.Diagnostics;

/// <summary>A detected problem. <paramref name="Code"/> is stable; the interface owns the displayed text.</summary>
public sealed record Finding(
    string Code,
    FindingSeverity Severity,
    string ComponentId,
    double MeasuredValue,
    double Threshold);
