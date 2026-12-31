using PcTwin.Core.Hardware;
using PcTwin.Core.Health;

namespace PcTwin.Core.Diagnostics.Rules;

/// <summary>Flags crashes and hardware errors of the last days.</summary>
public sealed class IncidentRule : IDiagnosticRule
{
    private static readonly TimeSpan _period = TimeSpan.FromDays(7);

    // One forced restart or one driver crash happens to everybody; one hardware error does not.
    private static readonly Watch[] _watches =
    [
        new(IncidentKind.DiskError, "DISK_ERRORS", FindingSeverity.Critical, ComponentKind.Storage, 1),
        new(IncidentKind.HardwareError, "HARDWARE_ERRORS", FindingSeverity.Warning, ComponentKind.Cpu, 1),
        new(IncidentKind.BlueScreen, "BLUE_SCREENS", FindingSeverity.Warning, ComponentKind.Motherboard, 1),
        new(IncidentKind.UnexpectedShutdown, "UNEXPECTED_SHUTDOWNS", FindingSeverity.Warning, ComponentKind.Motherboard, 2),
        new(IncidentKind.DisplayDriverReset, "DISPLAY_DRIVER_RESETS", FindingSeverity.Warning, ComponentKind.Gpu, 2),
    ];

    public IEnumerable<Finding> Evaluate(HardwareSnapshot snapshot, DiagnosticFacts facts)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(facts);
        var recent = facts.Incidents.Where(incident => snapshot.CapturedAt - incident.At < _period).ToList();
        return from watch in _watches
               let count = recent.Count(incident => incident.Kind == watch.Kind)
               where count >= watch.Minimum
               let component = snapshot.Find(watch.Component)
               where component is not null
               select new Finding(watch.Code, watch.Severity, component.Id, count, watch.Minimum);
    }

    private sealed record Watch(
        IncidentKind Kind, string Code, FindingSeverity Severity, ComponentKind Component, int Minimum);
}
