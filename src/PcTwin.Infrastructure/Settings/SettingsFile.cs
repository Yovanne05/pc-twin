using PcTwin.Core.Settings;

namespace PcTwin.Infrastructure.Settings;

/// <summary>Settings of the service. Only an administrator can write them (ADR-0005).</summary>
public sealed class SettingsFile(DataPaths paths)
{
    private readonly JsonFile<ServiceSettings> _file = new(paths.Settings, new ServiceSettings());

    /// <summary>A missing or damaged file means default settings: every feature off.</summary>
    public ServiceSettings Read() => _file.Read();

    public void Write(ServiceSettings settings) => _file.Write(settings);
}
