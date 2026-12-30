using System.Text.Json;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.Transport;

namespace PcTwin.App.Web;

/// <summary>The only thing the page can ask: turn a known setting on or off.</summary>
internal sealed record PageRequest(PageRequestType Type, ServiceSetting Setting, bool IsEnabled)
{
    /// <summary>Null when the message is anything else: it comes from a web page, so nothing is assumed.</summary>
    public static PageRequest? TryParse(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<PageRequest>(json, WireJson.Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

internal enum PageRequestType
{
    SetSetting,
}
