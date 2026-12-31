using PcTwin.Core.Settings;

namespace PcTwin.Infrastructure.Settings;

/// <summary>Preferences of the user, in a folder of their own.</summary>
public sealed class PreferencesFile(string folder)
{
    private readonly JsonFile<AppPreferences> _file =
        new(Path.Combine(folder, "preferences.json"), new AppPreferences());

    public static PreferencesFile Default { get; } = new(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PcTwin"));

    public AppPreferences Read() => _file.Read();

    public void Write(AppPreferences preferences)
    {
        Directory.CreateDirectory(folder);
        _file.Write(preferences);
    }
}
