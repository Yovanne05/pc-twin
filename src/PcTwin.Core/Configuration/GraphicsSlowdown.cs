namespace PcTwin.Core.Configuration;

[Flags]
public enum GraphicsSlowdown
{
    None = 0,
    Heat = 1,

    /// <summary>Its own power limit: normal for a card working at full speed.</summary>
    PowerLimit = 2,

    /// <summary>The power supply or its cable asks the card to slow down: not normal.</summary>
    PowerSupply = 4,
}
