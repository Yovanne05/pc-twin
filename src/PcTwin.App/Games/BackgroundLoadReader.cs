using System.ComponentModel;
using System.Diagnostics;
using PcTwin.Core.Games;

namespace PcTwin.App.Games;

/// <summary>Finds the programs that use the processor behind a game.</summary>
internal sealed class BackgroundLoadReader : IBackgroundLoadReader
{
    // Process 0 is the time when the processor does nothing.
    private const int IdleProcess = 0;

    private Dictionary<int, TimeSpan> _lastTimes = [];
    private long _lastRead;

    public IReadOnlyList<ProgramLoad> Read(int gameProcessId)
    {
        var elapsed = Stopwatch.GetElapsedTime(_lastRead);
        var isFirst = _lastRead == 0;
        _lastRead = Stopwatch.GetTimestamp();

        var times = new Dictionary<int, TimeSpan>();
        var loads = new Dictionary<string, double>();
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                if (process.Id is IdleProcess || process.Id == gameProcessId || ReadTime(process) is not { } time)
                {
                    continue;
                }

                times[process.Id] = time;
                if (_lastTimes.TryGetValue(process.Id, out var last) && time > last)
                {
                    var share = (time - last) / elapsed / Environment.ProcessorCount * 100;
                    loads[process.ProcessName] = loads.GetValueOrDefault(process.ProcessName) + share;
                }
            }
        }

        _lastTimes = times;
        return isFirst ? [] : [.. loads.Select(load => new ProgramLoad(load.Key, load.Value))];
    }

    private static TimeSpan? ReadTime(Process process)
    {
        try
        {
            return process.TotalProcessorTime;
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
        {
            // Protected by Windows, or just closed.
            return null;
        }
    }
}
