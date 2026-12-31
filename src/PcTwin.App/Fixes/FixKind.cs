namespace PcTwin.App.Fixes;

/// <summary>Everything the app can repair. None needs administrator rights (ADR-0010).</summary>
internal enum FixKind
{
    /// <summary>Highest refresh rate on every screen.</summary>
    RefreshRate,

    /// <summary>Balanced power plan instead of the power saver.</summary>
    PowerPlan,

    /// <summary>Old temporary files of the user. Cannot be undone.</summary>
    TemporaryFiles,
}
