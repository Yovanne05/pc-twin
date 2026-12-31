namespace PcTwin.Core.Configuration;

/// <summary>Part of the graphics memory that the processor can reach at once. Resizable BAR opens all of it.</summary>
public sealed record GraphicsAperture(string CardName, long Bytes);
