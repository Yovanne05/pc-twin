using PcTwin.Core.Hardware;

namespace PcTwin.Core.Games;

/// <summary>Turns the instants when images are shown into a rate per program. Can be used from several threads.</summary>
public sealed class FrameCounter
{
    private const int MaxPrograms = 8;

    private readonly Lock _lock = new();
    private readonly Dictionary<int, Track> _tracks = [];

    /// <param name="processId">Program that shows the image.</param>
    /// <param name="milliseconds">Instant on any clock, always the same.</param>
    public void Add(int processId, double milliseconds)
    {
        lock (_lock)
        {
            if (!_tracks.TryGetValue(processId, out var track))
            {
                _tracks.Add(processId, new Track { LastAt = milliseconds });
                return;
            }

            // Events of several processors can arrive slightly out of order.
            var duration = Math.Max(0, milliseconds - track.LastAt);
            track.LastAt = Math.Max(track.LastAt, milliseconds);
            track.Total += duration;
            track.Slowest = Math.Max(track.Slowest, duration);
            track.Count++;
        }
    }

    /// <summary>Rates since the previous call, fastest first. A program that shows nothing any more is forgotten.</summary>
    public IReadOnlyList<FrameRate> Drain()
    {
        lock (_lock)
        {
            var rates = _tracks
                .Where(pair => pair.Value.Total > 0)
                .Select(pair => new FrameRate(
                    pair.Key,
                    Math.Round(pair.Value.Count * 1000 / pair.Value.Total, 1),
                    Math.Round(pair.Value.Slowest, 1)))
                .OrderByDescending(rate => rate.FramesPerSecond)
                .Take(MaxPrograms)
                .ToList();

            foreach (var (processId, track) in _tracks.ToList())
            {
                if (track.Count == 0)
                {
                    _tracks.Remove(processId);
                }

                track.Reset();
            }

            return rates;
        }
    }

    private sealed class Track
    {
        public double LastAt { get; set; }

        public double Total { get; set; }

        public double Slowest { get; set; }

        public int Count { get; set; }

        public void Reset()
        {
            Total = 0;
            Slowest = 0;
            Count = 0;
        }
    }
}
