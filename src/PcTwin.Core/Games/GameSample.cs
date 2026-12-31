using PcTwin.Core.Hardware;

namespace PcTwin.Core.Games;

/// <summary>State of the PC during one second of play. A value that is not read is null.</summary>
public sealed record GameSample(DateTimeOffset At, ForegroundProgram? Program)
{
    private const double FullGpuLoad = 95;
    private const double FullThreadLoad = 85;
    private const double FullScreenShare = 0.97;

    public double? CpuLoad { get; init; }

    /// <summary>A game often waits for a single thread while the processor looks half idle.</summary>
    public double? BusiestThreadLoad { get; init; }

    public double? GpuLoad { get; init; }

    public double? CpuCelsius { get; init; }

    public double? GpuCelsius { get; init; }

    public double? MemoryLoad { get; init; }

    public FrameRate? Frames { get; init; }

    /// <summary>Highest refresh rate in use, 0 when unknown.</summary>
    public int ScreenHertz { get; init; }

    public bool IsGpuSlowedByHeat { get; init; }

    public GameLimit Limit
    {
        get
        {
            // First: a card at full load behind a fast enough screen is not a problem to solve.
            if (ScreenHertz > 0 && Frames?.FramesPerSecond >= ScreenHertz * FullScreenShare)
            {
                return GameLimit.Screen;
            }

            if (GpuLoad >= FullGpuLoad)
            {
                return GameLimit.Gpu;
            }

            return BusiestThreadLoad >= FullThreadLoad ? GameLimit.Cpu : GameLimit.Unclear;
        }
    }

    public static GameSample From(HardwareSnapshot snapshot, ForegroundProgram? program)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var processor = snapshot.Find(ComponentKind.Cpu);

        // With an integrated chip next to the real card, the busiest one runs the game.
        var card = snapshot.Components
            .Where(component => component.Kind == ComponentKind.Gpu)
            .MaxBy(component => component.MainLoad() ?? 0);
        return new GameSample(snapshot.CapturedAt, program)
        {
            CpuLoad = processor?.MainLoad(),
            BusiestThreadLoad = processor?.Sensors
                .Where(sensor => sensor.Kind == SensorKind.Load)
                .Max(sensor => (double?)sensor.Value),
            GpuLoad = card?.MainLoad(),
            CpuCelsius = processor?.HottestCelsius(),
            GpuCelsius = card?.HottestCelsius(),
            MemoryLoad = snapshot.Components
                .Where(component => component.Kind == ComponentKind.Memory && component.Name != "Virtual Memory")
                .Max(component => component.MainLoad()),
            Frames = snapshot.Frames.FirstOrDefault(frames => frames.ProcessId == program?.ProcessId),
        };
    }
}
