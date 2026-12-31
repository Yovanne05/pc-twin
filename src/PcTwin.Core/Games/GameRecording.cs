namespace PcTwin.Core.Games;

/// <summary>Figures of a game in progress. Kept as sums: a long evening takes no more memory than a short game.</summary>
internal sealed class GameRecording
{
    private const double StutterMilliseconds = 50;
    private const double StutterRatio = 3;
    private const double WorthNaming = 2;
    private const int MaxBackgroundPrograms = 5;

    // A longer gap means that the user was elsewhere, or that the PC slept.
    private static readonly TimeSpan _longestStep = TimeSpan.FromSeconds(5);

    private readonly Dictionary<GameLimit, int> _limits = [];
    private readonly Dictionary<string, double> _backgroundLoads = [];
    private readonly Average _cpuLoad = new();
    private readonly Average _gpuLoad = new();
    private readonly Average _framesPerSecond = new();
    private int _backgroundCount;
    private int _stutters;
    private int _secondsSlowedByHeat;
    private double? _highestCpu;
    private double? _highestGpu;
    private double? _highestMemory;

    private readonly DateTimeOffset _startedAt;

    public GameRecording(ForegroundProgram program, DateTimeOffset startedAt)
    {
        Program = program;
        _startedAt = startedAt;
        LastAt = startedAt;
    }

    public ForegroundProgram Program { get; }

    public DateTimeOffset LastAt { get; private set; }

    public TimeSpan PlayedTime { get; private set; }

    public void Add(GameSample sample)
    {
        var step = sample.At - LastAt;
        PlayedTime += step < _longestStep ? step : TimeSpan.Zero;
        LastAt = sample.At;

        _limits[sample.Limit] = _limits.GetValueOrDefault(sample.Limit) + 1;
        _cpuLoad.Add(sample.CpuLoad);
        _gpuLoad.Add(sample.GpuLoad);
        _highestCpu = Highest(_highestCpu, sample.CpuCelsius);
        _highestGpu = Highest(_highestGpu, sample.GpuCelsius);
        _highestMemory = Highest(_highestMemory, sample.MemoryLoad);
        _secondsSlowedByHeat += sample.IsGpuSlowedByHeat ? 1 : 0;
        if (sample.Frames is { } frames)
        {
            _framesPerSecond.Add(frames.FramesPerSecond);
            var usual = 1000 / frames.FramesPerSecond;
            _stutters += frames.SlowestMilliseconds >= Math.Max(StutterMilliseconds, usual * StutterRatio) ? 1 : 0;
        }
    }

    public void AddBackgroundPrograms(IReadOnlyList<ProgramLoad> programs)
    {
        _backgroundCount++;
        foreach (var (name, percent) in programs)
        {
            _backgroundLoads[name] = _backgroundLoads.GetValueOrDefault(name) + percent;
        }
    }

    public GameSession Summarize()
    {
        var total = _limits.Values.Sum();
        var (limit, count) = _limits.MaxBy(pair => pair.Value);
        var percent = (int)Math.Round(100d * count / total);

        // Below half of the time, naming a culprit would be a guess.
        return new GameSession(Program.Name, _startedAt, (int)Math.Round(PlayedTime.TotalMinutes))
        {
            Limit = percent >= 50 ? limit : GameLimit.Unclear,
            LimitPercent = percent,
            FramesPerSecond = _framesPerSecond.Value is { } rate ? Math.Round(rate, 1) : null,
            Stutters = _framesPerSecond.Value is null ? null : _stutters,
            CpuLoad = Round(_cpuLoad.Value),
            GpuLoad = Round(_gpuLoad.Value),
            HighestCpuCelsius = Round(_highestCpu),
            HighestGpuCelsius = Round(_highestGpu),
            HighestMemoryLoad = Round(_highestMemory),
            WasGpuSlowedByHeat = _secondsSlowedByHeat * 20 > total,
            BackgroundPrograms =
            [
                .. _backgroundLoads
                    .Select(pair => new ProgramLoad(pair.Key, Math.Round(pair.Value / _backgroundCount, 1)))
                    .Where(load => load.Percent >= WorthNaming)
                    .OrderByDescending(load => load.Percent)
                    .Take(MaxBackgroundPrograms),
            ],
        };
    }

    private static double? Highest(double? known, double? value) =>
        value is null || known > value ? known : value;

    private static int? Round(double? value) => value is { } known ? (int)Math.Round(known) : null;

    private sealed class Average
    {
        private double _sum;
        private int _count;

        public double? Value => _count == 0 ? null : _sum / _count;

        public void Add(double? value)
        {
            if (value is { } known)
            {
                _sum += known;
                _count++;
            }
        }
    }
}
