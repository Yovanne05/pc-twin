using PcTwin.Core.Twin;

namespace PcTwin.App.Twin;

/// <summary>Part of the app that follows the live measures.</summary>
internal interface ITwinObserver
{
    /// <summary>Called about every second.</summary>
    void Update(TwinState state);
}
