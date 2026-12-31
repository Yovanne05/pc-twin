using PcTwin.Core.Hardware;

namespace PcTwin.Core.Diagnostics;

/// <summary>How much hotter a component runs than before, at the same load.</summary>
public sealed record ThermalDrift(string ComponentName, ComponentKind ComponentKind, double Celsius)
{
    // Below, the temperature depends more on the room than on the cooling.
    private const int LowestBand = 3;
    private const int MinutesPerBand = 15;
    private const int MinutesInTotal = 120;

    /// <summary>Recent measures.</summary>
    public static TimeSpan RecentPeriod { get; } = TimeSpan.FromDays(7);

    /// <summary>Measures to compare with: from 90 to 30 days ago.</summary>
    public static (TimeSpan Oldest, TimeSpan Newest) ReferencePeriod { get; } =
        (TimeSpan.FromDays(90), TimeSpan.FromDays(30));

    /// <summary>Null when both periods do not share enough time at the same load.</summary>
    public static ThermalDrift? Compare(
        string componentName,
        ComponentKind componentKind,
        IEnumerable<LoadBand> reference,
        IEnumerable<LoadBand> recent)
    {
        var shared = Usable(reference)
            .Join(
                Usable(recent),
                before => before.Band,
                after => after.Band,
                (before, after) => (
                    Difference: after.Temperature - before.Temperature,
                    Minutes: Math.Min(before.Minutes, after.Minutes)))
            .ToList();
        var minutes = shared.Sum(band => band.Minutes);
        return minutes < MinutesInTotal
            ? null
            : new ThermalDrift(
                componentName,
                componentKind,
                Math.Round(shared.Sum(band => band.Difference * band.Minutes) / minutes, 1));
    }

    private static IEnumerable<LoadBand> Usable(IEnumerable<LoadBand> bands) =>
        bands.Where(band => band.Band >= LowestBand && band.Minutes >= MinutesPerBand);
}
