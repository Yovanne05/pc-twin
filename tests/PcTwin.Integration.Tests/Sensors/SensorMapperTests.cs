using PcTwin.Service.Sensors;

namespace PcTwin.Integration.Tests.Sensors;

public class SensorMapperTests
{
    [Theory]
    [InlineData("Core (Tctl/Tdie)", false)]
    [InlineData("GPU Hot Spot", false)]
    [InlineData("Core #1 Distance to TjMax", true)]
    [InlineData("Critical Temperature", true)]
    [InlineData("Thermal Sensor High Limit", true)]
    public void IsLimit_SensorName_SeparatesMeasuresFromLimits(string name, bool expected) =>
        Assert.Equal(expected, SensorMapper.IsLimit(name));
}
