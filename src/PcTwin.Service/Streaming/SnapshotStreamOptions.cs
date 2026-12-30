using PcTwin.Infrastructure.Transport;

namespace PcTwin.Service.Streaming;

internal sealed record SnapshotStreamOptions
{
    public string PipeName { get; init; } = SensorPipe.Name;

    public TimeSpan Interval { get; init; } = TimeSpan.FromSeconds(1);

    /// <summary>A client that stops reading is dropped after this delay, so it cannot keep the only slot.</summary>
    public TimeSpan WriteTimeout { get; init; } = TimeSpan.FromSeconds(5);
}
