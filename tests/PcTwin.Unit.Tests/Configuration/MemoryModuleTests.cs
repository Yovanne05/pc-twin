using PcTwin.Core.Configuration;

namespace PcTwin.Unit.Tests.Configuration;

public class MemoryModuleTests
{
    [Theory]
    [InlineData("CMK16GX4M2B3200C16", 3200)]
    [InlineData("F4-3600C18-8GVK", 3600)]
    [InlineData("KF432C16BB/8", 3200)]
    [InlineData("HX426C16FB3/8", 2666)]
    [InlineData("KF560C36BBEK2-32", 6000)]
    public void RatedSpeed_SpeedInThePartNumber_BeatsTheBasicSpeedOfTheBoard(string partNumber, int expected) =>
        Assert.Equal(expected, new MemoryModule(partNumber, 2133, 2133).RatedSpeed);

    [Theory]
    [InlineData("")]
    [InlineData("CT8G4DFRA32A")]
    [InlineData("M378A1K43EB2-CWE")]
    [InlineData("ABC1234-567")]
    public void RatedSpeed_NothingInThePartNumber_TrustsTheBoard(string partNumber) =>
        Assert.Equal(2133, new MemoryModule(partNumber, 2133, 2133).RatedSpeed);
}
