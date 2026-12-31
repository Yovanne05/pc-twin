using LibreHardwareMonitor.Hardware;
using PcTwin.Core.Hardware;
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

    [Theory]
    [InlineData("Life", SensorKind.Life)]
    [InlineData("Available Spare Threshold", null)]
    public void ToSensorKind_Level_OnlyKeepsTheLifeOfADrive(string name, SensorKind? expected) =>
        Assert.Equal(expected, SensorMapper.ToSensorKind(SensorType.Level, name));
}
