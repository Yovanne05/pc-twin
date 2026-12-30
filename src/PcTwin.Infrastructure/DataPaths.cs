namespace PcTwin.Infrastructure;

/// <summary>Files shared by the service, which writes them, and the app, which only reads them.</summary>
public sealed record DataPaths(string Folder)
{
    public static DataPaths Default { get; } = new(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "PcTwin"));

    public string Settings => Path.Combine(Folder, "settings.json");

    public string History => Path.Combine(Folder, "history.db");
}
