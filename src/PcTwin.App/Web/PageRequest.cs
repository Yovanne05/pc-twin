using System.Text.Json;
using System.Text.Json.Serialization;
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
