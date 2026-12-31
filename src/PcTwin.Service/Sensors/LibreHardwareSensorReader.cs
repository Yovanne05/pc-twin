using LibreHardwareMonitor.Hardware;
using PcTwin.Core.Hardware;

namespace PcTwin.Service.Sensors;

/// <summary>Only class that knows LibreHardwareMonitor. Not thread-safe: one reader, one caller.</summary>
internal sealed class LibreHardwareSensorReader : ISensorReader, IDisposable
{
    private readonly TimeProvider _timeProvider;
    private readonly Computer _computer;

    public LibreHardwareSensorReader(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        _computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsMotherboardEnabled = true,
            IsStorageEnabled = true,
        };
        _computer.Open();
    }

    public HardwareSnapshot Read()
    {
        var components = new List<HardwareComponent>();
        foreach (var hardware in _computer.Hardware)
        {
            Update(hardware);
            if (SensorMapper.ToComponentKind(hardware.HardwareType) is { } kind)
            {
                components.Add(ToComponent(hardware, kind));
            }
        }

        return new HardwareSnapshot(
            HardwareSnapshot.CurrentProtocolVersion,
            _timeProvider.GetUtcNow(),
            components,
            Frames: []);
    }

    public void Dispose() => _computer.Close();

    private static void Update(IHardware hardware)
    {
        hardware.Update();
        foreach (var child in hardware.SubHardware)
        {
            Update(child);
        }
    }

    private static HardwareComponent ToComponent(IHardware hardware, ComponentKind kind) =>
        new(hardware.Identifier.ToString(), hardware.Name, kind, [.. AllSensors(hardware).Select(ToReading).OfType<SensorReading>()]);

    // The fans of the motherboard are exposed by a child chip (Super I/O).
    private static IEnumerable<ISensor> AllSensors(IHardware hardware) =>
        hardware.Sensors.Concat(hardware.SubHardware.SelectMany(AllSensors));

    private static SensorReading? ToReading(ISensor sensor)
    {
        if (sensor.Value is not { } value || !float.IsFinite(value) || SensorMapper.IsLimit(sensor.Name))
        {
            return null;
        }

        return SensorMapper.ToSensorKind(sensor.SensorType, sensor.Name) is { } kind
            ? new SensorReading(sensor.Identifier.ToString(), sensor.Name, kind, Math.Round(value, 1))
            : null;
    }
}
