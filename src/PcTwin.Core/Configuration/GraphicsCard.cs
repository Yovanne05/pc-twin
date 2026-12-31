namespace PcTwin.Core.Configuration;

/// <summary>What the NVIDIA driver says about a card, besides its sensors.</summary>
/// <param name="Name">Same name as in the measures.</param>
/// <param name="ApertureBytes">Part of its memory that the processor can reach at once. Resizable BAR opens all of it.</param>
/// <param name="LinkWidth">Lanes in use between the card and the motherboard.</param>
/// <param name="HighestLinkWidth">Lanes that this card can use in this PC.</param>
/// <param name="Slowdown">Why the card is holding back right now.</param>
public sealed record GraphicsCard(
    string Name, long ApertureBytes, int LinkWidth, int HighestLinkWidth, GraphicsSlowdown Slowdown);
