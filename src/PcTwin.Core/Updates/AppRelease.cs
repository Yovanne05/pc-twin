namespace PcTwin.Core.Updates;

/// <summary>A published version, with what is needed to check its installer.</summary>
public sealed record AppRelease(Version Version, Uri InstallerUrl, string Sha256);
