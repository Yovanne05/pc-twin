using PcTwin.Core.Alerts;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Diagnostics.Rules;

namespace PcTwin.Unit.Tests.Alerts;

public class HeatAlertPolicyTests
{
    private static readonly Finding _hot = new(HighTemperatureRule.Code, FindingSeverity.Warning, "/cpu", 88, 85);
    private static readonly Finding _burning = _hot with { Severity = FindingSeverity.Critical };

    private readonly HeatAlertPolicy _policy = new();
    private DateTimeOffset _now = Snapshots.CapturedAt;

    [Fact]
    public void Update_ShortPeak_StaysQuiet()
    {
        Assert.Equal(0, CountAlerts(29, _hot));
        Assert.Equal(0, CountAlerts(60));
        Assert.Equal(0, CountAlerts(29, _hot));
    }

    [Fact]
    public void Update_StillHotAfterThirtySeconds_AlertsOnce() => Assert.Equal(1, CountAlerts(500, _hot));

    [Fact]
    public void Update_TemperatureAroundTheThreshold_StillAlerts()
    {
        var alerts = 0;
        for (var round = 0; round < 10; round++)
        {
            alerts += CountAlerts(3, _hot) + CountAlerts(3);
        }

        Assert.Equal(1, alerts);
    }

    [Fact]
    public void Update_HotForALongTime_RemindsEveryTenMinutes() => Assert.Equal(3, CountAlerts(1_300, _hot));

    [Fact]
    public void Update_BecomesCritical_AlertsAgainAtOnce()
    {
        CountAlerts(60, _hot);

        Assert.Equal(1, CountAlerts(5, _burning));
    }

    [Fact]
    public void Update_PcWasAsleep_StartsCountingAgain()
    {
        CountAlerts(5, _hot);
        _now += TimeSpan.FromHours(8);

        Assert.Equal(0, CountAlerts(5, _hot));
    }

    [Fact]
    public void Update_OtherFindings_NeverAlert() =>
        Assert.Equal(0, CountAlerts(100, _burning with { Code = StorageSpaceRule.Code }));

    private int CountAlerts(int seconds, params Finding[] findings)
    {
        var alerts = 0;
        for (var second = 0; second < seconds; second++)
        {
            alerts += _policy.Update(findings, _now).Count;
            _now += TimeSpan.FromSeconds(1);
        }

        return alerts;
    }
}
