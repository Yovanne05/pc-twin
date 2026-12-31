namespace PcTwin.App.Health;

/// <summary>Program started with Windows.</summary>
/// <param name="Id">Unique among the programs of the list.</param>
/// <param name="Name">As written by the program itself.</param>
/// <param name="IsEnabled">False when the user turned it off, here or in Windows.</param>
/// <param name="CanChange">False for a program of all users: only an administrator can change it.</param>
internal sealed record StartupProgram(string Id, string Name, bool IsEnabled, bool CanChange);
