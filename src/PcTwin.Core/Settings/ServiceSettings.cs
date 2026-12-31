namespace PcTwin.Core.Settings;

/// <summary>Everything is off until the user asks for it.</summary>
public sealed record ServiceSettings(bool IsHistoryEnabled = false, bool IsFrameRateEnabled = false)
{
    public ServiceSettings With(ServiceSetting setting, bool isEnabled) => setting switch
    {
        ServiceSetting.History => this with { IsHistoryEnabled = isEnabled },
        ServiceSetting.FrameRate => this with { IsFrameRateEnabled = isEnabled },
        _ => throw new ArgumentOutOfRangeException(nameof(setting), setting, "Unknown setting."),
    };
}
