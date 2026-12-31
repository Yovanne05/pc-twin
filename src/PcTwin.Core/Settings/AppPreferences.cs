namespace PcTwin.Core.Settings;

/// <summary>Choices of the user about the app itself. Unlike <see cref="ServiceSettings"/>, no administrator right is needed.</summary>
public sealed record AppPreferences(bool IsHeatAlertEnabled = true, int? PowerSupplyWatts = null)
{
    /// <summary>Below or above, it is a typing mistake.</summary>
    public static bool IsPlausiblePowerSupply(int watts) => watts is >= 150 and <= 3000;
}
