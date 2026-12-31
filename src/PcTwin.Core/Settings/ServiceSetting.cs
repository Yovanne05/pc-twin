namespace PcTwin.Core.Settings;

/// <summary>
/// Features of the service that can be turned on or off.
/// To add one: a value here, a property in <see cref="ServiceSettings"/>, a switch in the web interface.
/// </summary>
public enum ServiceSetting
{
    /// <summary>Record the measures as soon as the PC starts.</summary>
    History,

    /// <summary>Count the images shown by the games.</summary>
    FrameRate,
}
