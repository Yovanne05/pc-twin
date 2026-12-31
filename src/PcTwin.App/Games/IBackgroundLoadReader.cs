using PcTwin.Core.Games;

namespace PcTwin.App.Games;

internal interface IBackgroundLoadReader
{
    /// <summary>
    /// Processor time used by the other programs since the previous call. Slow: not for the interface thread.
    /// </summary>
    IReadOnlyList<ProgramLoad> Read(int gameProcessId);
}
