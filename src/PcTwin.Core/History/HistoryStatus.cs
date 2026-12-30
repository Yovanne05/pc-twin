namespace PcTwin.Core.History;

public sealed record HistoryStatus(DateTimeOffset? LastRecordedAt, long SizeBytes);
