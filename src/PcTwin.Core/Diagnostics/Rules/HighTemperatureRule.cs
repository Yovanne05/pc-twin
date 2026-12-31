using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>
/// Flags a component whose hottest sensor is over its threshold.
/// Thresholds are generic defaults, not the limits published for a given model.
/// </summary>
public sealed class HighTemperatureRule : IDiagnosticRule
{
    public const string Code = "HIGH_TEMPERATURE";

    // Motherboard is left out: unconnected probes report meaningless values.
    private static readonly Dictionary<ComponentKind, Thresholds> _thresholds = new()
    {
        [ComponentKind.Cpu] = new(Warning: 85, Critical: 95),
        [ComponentKind.Gpu] = new(Warning: 83, Critical: 90),
        [ComponentKind.Memory] = new(Warning: 60, Critical: 80),
        [ComponentKind.Storage] = new(Warning: 70, Critical: 80),
    };

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.Components.Select(Evaluate).OfType<Finding>();
    }

    private static Finding? Evaluate(HardwareComponent component)
    {
        var hottest = component.Sensors
            .Where(sensor => sensor.Kind == SensorKind.Temperature)
            .MaxBy(sensor => sensor.Value);
        if (hottest is null || !_thresholds.TryGetValue(component.Kind, out var thresholds))
        {
            return null;
        }

        if (hottest.Value >= thresholds.Critical)
        {
            return new Finding(Code, FindingSeverity.Critical, component.Id, hottest.Value, thresholds.Critical);
        }

        return hottest.Value >= thresholds.Warning
            ? new Finding(Code, FindingSeverity.Warning, component.Id, hottest.Value, thresholds.Warning)
            : null;
    }

    private sealed record Thresholds(double Warning, double Critical);
}
