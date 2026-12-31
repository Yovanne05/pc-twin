namespace PcTwin.Core.Health;

/// <summary>Something serious that Windows wrote in its event log.</summary>
public sealed record Incident(DateTimeOffset At, IncidentKind Kind);
