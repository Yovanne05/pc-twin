namespace PcTwin.App.Updates;

internal enum UpdateStatus
{
    /// <summary>Up to date, or not known: a missing network is not worth a message.</summary>
    None,
    Available,

    /// <summary>Waiting for the Windows prompt, then downloading.</summary>
    Installing,
    Cancelled,
    Failed,
}
