namespace PcTwin.App.Fixes;

/// <summary>Settings of Windows that the repairs change.</summary>
internal interface IFixTools
{
    /// <summary>Screens below their highest refresh rate: name, current rate, highest rate.</summary>
    IReadOnlyList<(string Screen, int CurrentHertz, int HighestHertz)> ReadSlowScreens();

    bool SetHertz(string screen, int hertz, bool isSaved);

    Guid? ReadPowerPlan();

    bool SetPowerPlan(Guid plan);
}
