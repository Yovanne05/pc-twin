using PcTwin.Infrastructure;

namespace PcTwin.Integration.Tests.Support;

/// <summary>Real files in a folder that disappears with the test.</summary>
internal sealed class TemporaryData : IDisposable
{
    public TemporaryData()
    {
        Directory.CreateDirectory(Paths.Folder);
    }

    public DataPaths Paths { get; } = new(Path.Combine(Path.GetTempPath(), $"PcTwin.Tests.{Guid.NewGuid():N}"));

    public void Dispose() => Directory.Delete(Paths.Folder, recursive: true);
}
