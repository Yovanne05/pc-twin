namespace PcTwin.Infrastructure.Updates;

public static class GitHubHttp
{
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(20);

    /// <summary>GitHub requires a name: this one says nothing about the user or the PC.</summary>
    public static HttpClient CreateClient() => new()
    {
        Timeout = _timeout,
        DefaultRequestHeaders = { { "User-Agent", "PcTwin" } },
    };
}
