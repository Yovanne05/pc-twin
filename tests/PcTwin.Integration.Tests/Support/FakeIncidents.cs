using PcTwin.App.Health;
using PcTwin.Core.Health;

namespace PcTwin.Integration.Tests.Support;

internal sealed class FakeIncidents : IIncidentReader
{
    public IReadOnlyList<Incident> Read(DateTimeOffset since) => [];
}
