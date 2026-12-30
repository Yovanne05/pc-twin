using PcTwin.Contracts.Hardware;

namespace PcTwin.Service.Sensors;

internal interface ISensorReader
{
    HardwareSnapshot Read();
}
