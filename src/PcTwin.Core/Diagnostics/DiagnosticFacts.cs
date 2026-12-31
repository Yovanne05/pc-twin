using PcTwin.Core.Configuration;

namespace PcTwin.Core.Diagnostics;

/// <summary>What the rules need besides the live measures. It changes rarely and is slower to read.</summary>
public sealed record DiagnosticFacts(SystemConfiguration Configuration, IReadOnlyList<ThermalDrift> Drifts)
{
    public static DiagnosticFacts None { get; } = new(SystemConfiguration.Unknown, []);
}
