using PcTwin.App.Elevation;

namespace PcTwin.Integration.Tests.Support;

/// <summary>Stands for the Windows prompt and the elevated program.</summary>
internal sealed class FakeServiceProgram(Func<ProgramResult> run) : IServiceProgram
{
    public bool IsAvailable => true;

    public bool IsInstalled { get; init; } = true;

    public int CallCount { get; private set; }

    public IReadOnlyList<string>? LastArguments { get; private set; }

    public TaskCompletionSource? Gate { get; init; }

    public async Task<ProgramResult> RunAsync(IReadOnlyList<string> arguments, CancellationToken ct)
    {
        CallCount++;
        LastArguments = arguments;
        if (Gate is not null)
        {
            await Gate.Task;
        }

        return run();
    }
}
