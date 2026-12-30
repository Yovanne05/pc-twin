using PcTwin.Core.Settings;
using PcTwin.Infrastructure;
using PcTwin.Infrastructure.Settings;

namespace PcTwin.Service.Settings;

/// <summary>Applies <c>set history on</c>. The running service reads the file again by itself.</summary>
internal static class SettingsCommandLine
{
    public static int Run(SetSettingCommand command, DataPaths paths, TextWriter error)
    {
        try
        {
            DataFolderGuard.EnsureCreated(paths);
            var file = new SettingsFile(paths);
            file.Write(file.Read().With(command.Setting, command.IsEnabled));
            return 0;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            error.WriteLine($"Réglage non enregistré : {exception.Message}");
            return 1;
        }
    }
}
