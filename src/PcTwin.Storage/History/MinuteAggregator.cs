using PcTwin.Contracts.Hardware;

namespace PcTwin.Storage.History;

/// <summary>Turns snapshots into one summary per minute.</summary>
public sealed class MinuteAggregator
{
    private readonly Dictionary<string, MeasureSummary> _measures = [];
    private DateTimeOffset _minute;

    /// <summary>Returns the previous minute when this snapshot starts a new one.</summary>
    public MinuteSummary? Add(HardwareSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var minute = ToMinute(snapshot.CapturedAt);
        var completed = minute == _minute ? null : Flush();
        _minute = minute;

        foreach (var component in snapshot.Components)
        {
            foreach (var sensor in component.Sensors.Where(sensor => RecordedMeasures.Includes(component.Kind, sensor)))
            {
                _measures[sensor.Id] = _measures.TryGetValue(sensor.Id, out var known)
                    ? Merge(known, sensor.Value)
                    : Start(component, sensor);
            }
        }

        return completed;
    }

    /// <summary>Returns the current minute, even unfinished, and forgets it. Null when there is nothing.</summary>
    public MinuteSummary? Flush()
    {
        if (_measures.Count == 0)
        {
            return null;
        }

        var summary = new MinuteSummary(_minute, [.. _measures.Values]);
        _measures.Clear();
        return summary;
    }

    private static DateTimeOffset ToMinute(DateTimeOffset instant) =>
        DateTimeOffset.FromUnixTimeSeconds(instant.ToUnixTimeSeconds() / 60 * 60);

    private static MeasureSummary Start(HardwareComponent component, SensorReading sensor) => new(
        component.Name, component.Kind, sensor.Id, sensor.Name, sensor.Kind, sensor.Value, sensor.Value, sensor.Value, 1);

    private static MeasureSummary Merge(MeasureSummary known, double value) => known with
    {
        Min = Math.Min(known.Min, value),
        Average = known.Average + ((value - known.Average) / (known.Count + 1)),
        Max = Math.Max(known.Max, value),
        Count = known.Count + 1,
    };
}
