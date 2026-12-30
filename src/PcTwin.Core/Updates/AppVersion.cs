using System.Reflection;

namespace PcTwin.Core.Updates;

/// <summary>Versions are always written with three numbers: 1.2.3.</summary>
public static class AppVersion
{
    public static Version Of(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var version = assembly.GetName().Version ?? new Version(0, 0, 0);
        return new Version(version.Major, version.Minor, version.Build);
    }

    /// <summary>Reads the tag of a release, such as v1.2.3. Null when it is anything else.</summary>
    public static Version? TryParseTag(string tag)
    {
        ArgumentNullException.ThrowIfNull(tag);
        return tag.StartsWith('v')
            && Version.TryParse(tag.AsSpan(1), out var version)
            && version is { Build: >= 0, Revision: < 0 }
            // Refuses other ways to write the same number, such as 01.
            && $"v{version}" == tag
                ? version
                : null;
    }
}
