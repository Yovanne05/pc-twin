using PcTwin.Core.Twin;

namespace PcTwin.App.Web;

/// <summary>Message from the app to the page.</summary>
internal sealed record PageMessage(PageMessageType Type, object Payload);

internal enum PageMessageType
{
    TwinState,
    Settings,
    Update,
    History,
    Health,
    Games,
    Fix,
}
