namespace PcTwin.Core.Updates;

/// <summary>
/// Command line that installs the latest version: <c>update</c>.
/// It takes no address, file or version: the elevated program finds them by itself (ADR-0007).
/// </summary>
public static class UpdateCommand
{
    private const string Verb = "update";

    public static IReadOnlyList<string> Arguments { get; } = [Verb];

    public static bool Matches(IReadOnlyList<string> arguments) => arguments is [Verb];
}
