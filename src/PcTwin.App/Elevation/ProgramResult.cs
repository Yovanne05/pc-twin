namespace PcTwin.App.Elevation;

internal enum ProgramResult
{
    Done,

    /// <summary>The user refused the Windows prompt.</summary>
    Cancelled,
    Failed,
}
