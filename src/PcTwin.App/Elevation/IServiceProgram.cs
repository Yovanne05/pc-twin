namespace PcTwin.App.Elevation;

/// <summary>The service program, run once as administrator. It only accepts a fixed list of commands.</summary>
internal interface IServiceProgram
{
    bool IsAvailable { get; }

    /// <summary>False when the program comes from the build folder of a developer.</summary>
    bool IsInstalled { get; }

    Task<ProgramResult> RunAsync(IReadOnlyList<string> arguments, CancellationToken ct);
}
