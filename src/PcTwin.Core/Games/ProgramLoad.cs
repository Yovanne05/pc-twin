namespace PcTwin.Core.Games;

/// <summary>Share of the whole processor used by a program, in percent.</summary>
public sealed record ProgramLoad(string Name, double Percent);
