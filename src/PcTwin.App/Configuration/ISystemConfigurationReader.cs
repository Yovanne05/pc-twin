using PcTwin.Core.Configuration;

namespace PcTwin.App.Configuration;

internal interface ISystemConfigurationReader
{
    /// <summary>Slow the first time: not for the interface thread.</summary>
    SystemConfiguration Read();
}
