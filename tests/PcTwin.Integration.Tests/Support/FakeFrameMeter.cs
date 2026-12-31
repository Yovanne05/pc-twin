using PcTwin.Core.Hardware;
using PcTwin.Service.Games;

namespace PcTwin.Integration.Tests.Support;

internal sealed class FakeFrameMeter : IFrameMeter
{
    public static FrameRate Rate { get; } = new(7, 120, 11);

    public IReadOnlyList<FrameRate> Read() => [Rate];

    public void Stop()
    {
    }
}
