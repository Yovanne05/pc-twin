using PcTwin.Core.Games;
using PcTwin.Infrastructure.Settings;

namespace PcTwin.Infrastructure.Games;

/// <summary>Games played, in a file of the user.</summary>
public sealed class GameLogFile(string folder)
{
    private readonly JsonFile<GameLog> _file = new(Path.Combine(folder, "games.json"), GameLog.Empty);

    public GameLog Read() => _file.Read();

    public void Write(GameLog log)
    {
        Directory.CreateDirectory(folder);
        _file.Write(log);
    }
}
