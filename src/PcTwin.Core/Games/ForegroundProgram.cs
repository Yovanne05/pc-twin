namespace PcTwin.Core.Games;

/// <summary>Program in front of the user.</summary>
public sealed record ForegroundProgram(int ProcessId, string Name, bool IsFullScreen);
