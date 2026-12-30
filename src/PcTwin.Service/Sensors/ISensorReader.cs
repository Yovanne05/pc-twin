using PcTwin.Core.Hardware;

namespace PcTwin.Service.Sensors;

internal interface ISensorReader
{
    HardwareSnapshot Read();
}
