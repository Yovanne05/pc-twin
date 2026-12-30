using PcTwin.Integration.Tests.Support;
using PcTwin.Service.Sensors;

namespace PcTwin.Integration.Tests.Sensors;

public class SharedSensorReaderTests
{
    [Fact]
    public void Read_NobodyAsks_DoesNotOpenTheDriver()
    {
        using var reader = new SharedSensorReader(() => throw new InvalidOperationException("opened"), TimeProvider.System);

        Assert.Throws<InvalidOperationException>(reader.Read);
    }

    [Fact]
    public void Read_TwoUsersAtTheSameTime_ReadTheSensorsOnce()
    {
        var time = new ManualTime(DateTimeOffset.UnixEpoch);
        var sensors = new StubSensorReader(time);
        using var reader = new SharedSensorReader(() => sensors, time);

        Assert.Same(reader.Read(), reader.Read());
        Assert.Equal(1, sensors.ReadCount);

        time.Advance(TimeSpan.FromSeconds(1));
        reader.Read();
        Assert.Equal(2, sensors.ReadCount);
    }
}
