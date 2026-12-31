using System.Globalization;
using PcTwin.Core.Hardware;

namespace PcTwin.Service.Probe;

/// <summary>Text report of what this PC exposes. First thing to run on a new machine.</summary>
internal static class ProbeReport
{
    public static void Write(TextWriter output, HardwareSnapshot snapshot, bool isElevated)
    {
        output.WriteLine(isElevated
            ? "Droits administrateur : oui"
            : "Droits administrateur : NON, certains capteurs vont manquer");

        foreach (var component in snapshot.Components)
        {
            output.WriteLine();
            output.WriteLine($"[{component.Kind}] {component.Name}");
            foreach (var sensor in component.Sensors.OrderBy(sensor => sensor.Kind))
            {
                var value = sensor.Value.ToString("0.0", CultureInfo.InvariantCulture);
                output.WriteLine($"  {sensor.Kind,-12} {sensor.Name,-32} {value,8} {UnitOf(sensor.Kind)}");
            }
        }

        output.WriteLine();
        output.WriteLine($"Température CPU : {Presence(snapshot, ComponentKind.Cpu, SensorKind.Temperature)}");
        output.WriteLine($"Température GPU : {Presence(snapshot, ComponentKind.Gpu, SensorKind.Temperature)}");
        output.WriteLine($"Ventilateurs    : {Presence(snapshot, ComponentKind.Motherboard, SensorKind.Fan)}");
    }

    private static string Presence(HardwareSnapshot snapshot, ComponentKind component, SensorKind sensor)
    {
        // A sensor stuck at zero is what a missing driver looks like.
        var isRead = snapshot.Components
            .Where(candidate => candidate.Kind == component)
            .SelectMany(candidate => candidate.Sensors)
            .Any(candidate => candidate.Kind == sensor && candidate.Value > 0);
        return isRead ? "OK" : "ABSENT";
    }

    private static string UnitOf(SensorKind kind) => kind switch
    {
        SensorKind.Temperature => "°C",
        SensorKind.Load => "%",
        SensorKind.Power => "W",
        SensorKind.Fan => "tr/min",
        SensorKind.Clock => "MHz",
        SensorKind.Life => "%",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown sensor kind."),
    };
}
