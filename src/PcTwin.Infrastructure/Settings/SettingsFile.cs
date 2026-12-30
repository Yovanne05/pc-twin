using System.Text.Json;
using PcTwin.Core.Settings;
using PcTwin.Infrastructure.Transport;

namespace PcTwin.Infrastructure.Settings;

public sealed class SettingsFile(DataPaths paths)
{
    private const int ReplaceAttempts = 20;
    private static readonly TimeSpan _replaceDelay = TimeSpan.FromMilliseconds(50);

    /// <summary>A missing or damaged file means default settings: every feature off.</summary>
    public ServiceSettings Read()
    {
        try
        {
            using var stream = new FileStream(
                paths.Settings, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            return JsonSerializer.Deserialize<ServiceSettings>(stream, WireJson.Options) ?? new ServiceSettings();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return new ServiceSettings();
        }
    }

    /// <summary>Replaces the file in one step, so that a reader never sees half of it.</summary>
    public void Write(ServiceSettings settings)
    {
        var temporary = paths.Settings + ".tmp";
        File.WriteAllBytes(temporary, JsonSerializer.SerializeToUtf8Bytes(settings, WireJson.Options));
        Replace(temporary);
    }

    // Windows refuses to replace a file while it is being read, which only lasts an instant.
    private void Replace(string temporary)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                File.Move(temporary, paths.Settings, overwrite: true);
                return;
            }
            catch (Exception exception) when (
                attempt < ReplaceAttempts && (exception is IOException or UnauthorizedAccessException))
            {
                Thread.Sleep(_replaceDelay);
            }
        }
    }
}
