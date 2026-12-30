using PcTwin.Contracts.Hardware;
using PcTwin.Service.Sensors;

namespace PcTwin.Integration.Tests;

internal sealed class FakeSensorReader : ISensorReader
{
    public HardwareSnapshot Read() => new(
        HardwareSnapshot.CurrentProtocolVersion,
        DateTimeOffset.UnixEpoch,
        [new HardwareComponent("/cpu/0", "Fake CPU", ComponentKind.Cpu, [new SensorReading("/cpu/0/t", "Core", SensorKind.Temperature, 97)])]);
}
