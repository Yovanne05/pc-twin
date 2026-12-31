namespace PcTwin.Infrastructure;

/// <summary>Files shared by the service, which writes them, and the app, which only reads them.</summary>
public sealed record DataPaths(string Folder)
{
    public static DataPaths Default { get; } = new(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "PcTwin"));

    /// <summary>Folder of the current user, for what the app itself writes.</summary>
    public static string UserFolder { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PcTwin");

    public string Settings => Path.Combine(Folder, "settings.json");

    /// <summary>Holds the installer of the last update.</summary>
    public string Updates => Path.Combine(Folder, "updates");

    public string History => Path.Combine(Folder, "history.db");
}
