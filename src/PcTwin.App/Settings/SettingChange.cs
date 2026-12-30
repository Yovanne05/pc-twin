namespace PcTwin.App.Settings;

/// <summary>Result of the last change asked by the user.</summary>
internal enum SettingChange
{
    /// <summary>Nothing asked, or done.</summary>
    Idle,

    /// <summary>Windows is asking for the administrator rights.</summary>
    Pending,
    Cancelled,
    Failed,
}
