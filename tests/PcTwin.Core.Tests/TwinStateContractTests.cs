using System.Text.Json;
using System.Text.Json.Nodes;
using PcTwin.Contracts.Hardware;
using PcTwin.Contracts.Transport;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Twin;

namespace PcTwin.Core.Tests;

/// <summary>The same file is parsed by the web tests: if one side changes the message, a test breaks.</summary>
public class TwinStateContractTests
{
    [Fact]
    public async Task Serialize_ConnectedState_MatchesTheSharedFixture()
    {
        var snapshot = Snapshots.Of(
            new HardwareComponent("/amdcpu/0", "AMD Ryzen 5 5600", ComponentKind.Cpu,
            [
                new SensorReading("/amdcpu/0/temperature/2", "Core (Tctl/Tdie)", SensorKind.Temperature, 88.5),
                new SensorReading("/amdcpu/0/load/0", "CPU Total", SensorKind.Load, 42),
            ]),
            new HardwareComponent("/motherboard", "MSI B550-A PRO", ComponentKind.Motherboard,
            [
                new SensorReading("/lpc/nct6687d/0/fan/0", "CPU Fan", SensorKind.Fan, 1250),
            ]));
        var fixture = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "fixtures", "twin-state.json"),
            TestContext.Current.CancellationToken);

        var actual = JsonSerializer.SerializeToNode(
            TwinState.From(snapshot, DiagnosticEngine.CreateDefault()), WireJson.Options);

        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(fixture), actual), actual?.ToJsonString());
    }
}
