using System.Text.Json;
using System.Text.Json.Serialization;
using PcTwin.App.Fixes;
using PcTwin.Core.History;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.Transport;

namespace PcTwin.App.Web;

/// <summary>Everything the page can ask: one record per request, and nothing else.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(SetSettingRequest), "SET_SETTING")]
[JsonDerivedType(typeof(SetHeatAlertRequest), "SET_HEAT_ALERT")]
[JsonDerivedType(typeof(ShowHistoryRequest), "SHOW_HISTORY")]
[JsonDerivedType(typeof(InstallUpdateRequest), "INSTALL_UPDATE")]
[JsonDerivedType(typeof(SetPowerSupplyRequest), "SET_POWER_SUPPLY")]
[JsonDerivedType(typeof(SetStartupProgramRequest), "SET_STARTUP_PROGRAM")]
[JsonDerivedType(typeof(OpenStartupSettingsRequest), "OPEN_STARTUP_SETTINGS")]
[JsonDerivedType(typeof(MarkChangeRequest), "MARK_CHANGE")]
[JsonDerivedType(typeof(ClearChangeRequest), "CLEAR_CHANGE")]
[JsonDerivedType(typeof(ApplyFixRequest), "APPLY_FIX")]
[JsonDerivedType(typeof(ConfirmFixRequest), "CONFIRM_FIX")]
[JsonDerivedType(typeof(UndoFixRequest), "UNDO_FIX")]
internal abstract record PageRequest
{
    /// <summary>Null when the message is anything else: it comes from a web page, so nothing is assumed.</summary>
    public static PageRequest? TryParse(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<PageRequest>(json, WireJson.Options);
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException)
        {
            // NotSupportedException: the type is missing.
            return null;
        }
    }
}

internal sealed record SetSettingRequest(ServiceSetting Setting, bool IsEnabled) : PageRequest;

internal sealed record SetHeatAlertRequest(bool IsEnabled) : PageRequest;

internal sealed record ShowHistoryRequest(HistoryRange Range) : PageRequest;

internal sealed record InstallUpdateRequest : PageRequest;

internal sealed record SetPowerSupplyRequest(int? Watts) : PageRequest;

internal sealed record SetStartupProgramRequest(string Id, bool IsEnabled) : PageRequest;

internal sealed record OpenStartupSettingsRequest : PageRequest;

internal sealed record MarkChangeRequest(string Label) : PageRequest;

internal sealed record ClearChangeRequest : PageRequest;

internal sealed record ApplyFixRequest(FixKind Fix) : PageRequest;

internal sealed record ConfirmFixRequest : PageRequest;

internal sealed record UndoFixRequest : PageRequest;
