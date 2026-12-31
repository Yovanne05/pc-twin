namespace PcTwin.Core.Diagnostics;

/// <summary>From the least to the most serious: the order matters.</summary>
public enum FindingSeverity
{
    /// <summary>Nothing is wrong, but the PC could do better.</summary>
    Info,
    Warning,
    Critical,
}
