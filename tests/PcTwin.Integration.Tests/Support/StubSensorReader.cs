using PcTwin.Core.Hardware;
using PcTwin.Service.Sensors;

namespace PcTwin.Integration.Tests.Support;

/// <summary>A processor whose temperature is chosen by the test.</summary>
internal sealed class StubSensorReader(TimeProvider time) : ISensorReader
{
    public double Temperature { get; set; } = 50;

    public int ReadCount { get; private set; }

    public HardwareSnapshot Read()
    {
        ReadCount++;
        return new HardwareSnapshot(HardwareSnapshot.CurrentProtocolVersion, time.GetUtcNow(),
        [
            new HardwareComponent("/cpu/0", "Test CPU", ComponentKind.Cpu,
            [
                new SensorReading("/cpu/0/temperature/0", "Core", SensorKind.Temperature, Temperature),
                new SensorReading("/cpu/0/load/0", "CPU Total", SensorKind.Load, 20),
                new SensorReading("/cpu/0/load/1", "CPU Core #1", SensorKind.Load, 80),
                new SensorReading("/cpu/0/power/0", "Package", SensorKind.Power, 0),
            ]),
        ],
        Frames: []);
    }
}
