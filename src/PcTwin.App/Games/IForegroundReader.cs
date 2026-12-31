using PcTwin.Core.Games;

namespace PcTwin.App.Games;

internal interface IForegroundReader
{
    ForegroundProgram? Read();
}
