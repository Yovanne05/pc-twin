
namespace PcTwin.Core.History;

/// <summary>Everything recorded during one minute.</summary>
public sealed record MinuteSummary(DateTimeOffset Minute, IReadOnlyList<MeasureSummary> Measures);
