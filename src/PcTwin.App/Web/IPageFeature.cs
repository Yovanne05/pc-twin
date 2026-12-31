namespace PcTwin.App.Web;

/// <summary>Part of the app that shows a state on the page and answers some of its requests.</summary>
internal interface IPageFeature
{
    event EventHandler? Changed;

    PageMessageType MessageType { get; }

    /// <summary>Its JSON shape is locked by a file of tests/fixtures.</summary>
    object State { get; }

    /// <summary>Works in the background until the window closes.</summary>
    Task RunAsync(CancellationToken ct);

    /// <summary>Null when the request is for another feature.</summary>
    Task? TryApply(PageRequest request, CancellationToken ct);
}
