namespace PcTwin.Core.Settings;

/// <summary>
/// Command line that changes one setting: <c>set history on</c>.
/// The app writes it and the elevated service program reads it: nothing else is accepted (ADR-0005).
/// </summary>
public sealed record SetSettingCommand(ServiceSetting Setting, bool IsEnabled)
{
    private const string Verb = "set";

    private static readonly Dictionary<string, ServiceSetting> _names = new(StringComparer.Ordinal)
    {
        ["history"] = ServiceSetting.History,
        ["frame-rate"] = ServiceSetting.FrameRate,
    };

    public static SetSettingCommand? TryParse(IReadOnlyList<string> arguments) =>
        arguments is [Verb, var name, "on" or "off"] && _names.TryGetValue(name, out var setting)
            ? new SetSettingCommand(setting, arguments[2] == "on")
            : null;

    public IReadOnlyList<string> ToArguments() =>
        [Verb, _names.Single(pair => pair.Value == Setting).Key, IsEnabled ? "on" : "off"];
}
