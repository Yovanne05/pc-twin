namespace PcTwin.Core.Games;

/// <summary>What keeps a game from running faster.</summary>
public enum GameLimit
{
    /// <summary>Neither part is at its maximum: the game itself, or a limit set in its options.</summary>
    Unclear,
    Gpu,
    Cpu,

    /// <summary>The game already shows as many images as the screen can.</summary>
    Screen,
}
