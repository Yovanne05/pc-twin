using PcTwin.Core.Health;

namespace PcTwin.App.Health;

internal interface IIncidentReader
{
    /// <summary>Slow: not for the interface thread.</summary>
    IReadOnlyList<Incident> Read(DateTimeOffset since);
}
