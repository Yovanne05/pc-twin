using PcTwin.Core.Hardware;

namespace PcTwin.Service.Games;

internal interface IFrameMeter
{
    /// <summary>Images counted since the previous call. Empty while the setting is off.</summary>
    IReadOnlyList<FrameRate> Read();

    /// <summary>Nobody is watching any more. The next reading starts again.</summary>
    void Stop();
}
