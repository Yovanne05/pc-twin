using System.Text.Json;
using PcTwin.Infrastructure.Transport;

namespace PcTwin.Infrastructure.Settings;

/// <summary>Small file that several programs can read while one replaces it.</summary>
internal sealed class JsonFile<T>(string path, T defaults)
    where T : class
{
    private const int ReplaceAttempts = 20;
    private static readonly TimeSpan _replaceDelay = TimeSpan.FromMilliseconds(50);

    /// <summary>A missing or damaged file means default values.</summary>
    public T Read()
    {
        try
        {
            using var stream = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            return JsonSerializer.Deserialize<T>(stream, WireJson.Options) ?? defaults;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return defaults;
        }
    }

    /// <summary>Replaces the file in one step, so that a reader never sees half of it.</summary>
    public void Write(T content)
    {
        var temporary = path + ".tmp";
        File.WriteAllBytes(temporary, JsonSerializer.SerializeToUtf8Bytes(content, WireJson.Options));
        Replace(temporary);
    }

    // Windows refuses to replace a file while it is being read, which only lasts an instant.
    private void Replace(string temporary)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                File.Move(temporary, path, overwrite: true);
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
