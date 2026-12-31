using PcTwin.Core.Health;

namespace PcTwin.App.Health;

/// <summary>What the health screen shows. Its JSON shape is locked by tests/fixtures/health-state.json.</summary>
/// <param name="Incidents">Last 30 days, most recent first.</param>
/// <param name="PeakWatts">Highest use seen in the history. Null without history.</param>
/// <param name="PowerSupplyWatts">Given by the user: no PC can read it.</param>
/// <param name="StartupPrograms">Programs started with Windows.</param>
internal sealed record HealthState(
    IReadOnlyList<Incident> Incidents,
    int? PeakWatts,
    int? PowerSupplyWatts,
    IReadOnlyList<StartupProgram> StartupPrograms);
