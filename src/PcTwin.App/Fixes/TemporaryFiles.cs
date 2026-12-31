using System.IO;

namespace PcTwin.App.Fixes;

/// <summary>Deletes the old files of a temporary folder, and never leaves that folder.</summary>
internal static class TemporaryFiles
{
    private static readonly TimeSpan _minimumAge = TimeSpan.FromDays(7);

    /// <summary>Returns the number of bytes freed. A file in use is left alone.</summary>
    public static long DeleteOld(string folder, DateTime utcNow)
    {
        // A link could lead to the documents of the user: links are neither followed nor deleted.
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.ReparsePoint | FileAttributes.System,
        };
        var freed = 0L;
        foreach (var file in new DirectoryInfo(folder).EnumerateFiles("*", options))
        {
            try
            {
                // A program can copy an old file: the date of creation counts too.
                if (utcNow - file.LastWriteTimeUtc < _minimumAge || utcNow - file.CreationTimeUtc < _minimumAge)
                {
                    continue;
                }

                var size = file.Length;
                file.Delete();
                freed += size;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // In use, or already gone.
            }
        }

        return freed;
    }
}
