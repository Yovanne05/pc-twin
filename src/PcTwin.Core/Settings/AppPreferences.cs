namespace PcTwin.Core.Settings;

/// <summary>Choices of the user about the app itself. Unlike <see cref="ServiceSettings"/>, no administrator right is needed.</summary>
public sealed record AppPreferences(bool IsHeatAlertEnabled = true);
