using PcTwin.Core.Configuration;
using PcTwin.Core.Health;

namespace PcTwin.Core.Diagnostics;

/// <summary>What the rules need besides the live measures. It changes rarely and is slower to read.</summary>
public sealed record DiagnosticFacts
{
    public static DiagnosticFacts None { get; } = new();

    public SystemConfiguration Configuration { get; init; } = SystemConfiguration.Unknown;

    public IReadOnlyList<ThermalDrift> Drifts { get; init; } = [];

    public IReadOnlyList<Incident> Incidents { get; init; } = [];

    /// <summary>Null without history, or when the user did not give the power of the supply.</summary>
    public PowerUse? Power { get; init; }
}
