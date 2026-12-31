using PcTwin.Core.Configuration;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Diagnostics.Rules;
using PcTwin.Core.Hardware;

namespace PcTwin.Unit.Tests.Diagnostics;

public class ThermalDriftTests
{
    [Fact]
    public void Compare_SameLoads_WeighsEachBandByItsSharedTime()
    {
        // +10 °C during 100 shared minutes, +4 °C during 50.
        var drift = Compare([new(5, 60, 100), new(9, 70, 500)], [new(5, 70, 300), new(9, 74, 50)]);

        Assert.Equal(8, drift?.Celsius);
    }

    [Fact]
    public void Compare_HeavierUseThanBefore_IsNotADrift()
    {
        // Office work then, games now: hotter, but never at the same load.
        Assert.Null(Compare([new(3, 50, 1000)], [new(9, 80, 1000)]));
    }

    [Fact]
    public void Compare_IdlePc_IsIgnored() => Assert.Null(Compare([new(0, 30, 9000)], [new(0, 45, 9000)]));

    [Fact]
    public void Compare_TooLittleTime_SaysNothing() => Assert.Null(Compare([new(5, 60, 119)], [new(5, 90, 119)]));

    [Theory]
    [InlineData(8, "AMD Ryzen 5 5600", true)]
    [InlineData(7.9, "AMD Ryzen 5 5600", false)]
    [InlineData(20, "Replaced CPU", false)]
    public void Rule_DriftOfAPresentComponent_IsReported(double celsius, string component, bool isReported)
    {
        var pc = Snapshots.Of(new HardwareComponent("/cpu", "AMD Ryzen 5 5600", ComponentKind.Cpu, []));
        var facts = new DiagnosticFacts(
            SystemConfiguration.Unknown, [new ThermalDrift(component, ComponentKind.Cpu, celsius)]);

        Assert.Equal(isReported ? 1 : 0, new ThermalDriftRule().Evaluate(pc, facts).Count());
    }

    private static ThermalDrift? Compare(LoadBand[] reference, LoadBand[] recent) =>
        ThermalDrift.Compare("CPU", ComponentKind.Cpu, reference, recent);
}
