namespace PcTwin.Core.Hardware;

/// <summary>Kind of measure. Each kind has a single unit across the whole app.</summary>
public enum SensorKind
{
    /// <summary>Degrees Celsius.</summary>
    Temperature,

    /// <summary>Percent, 0 to 100.</summary>
    Load,

    /// <summary>Watts.</summary>
    Power,

    /// <summary>Rotations per minute.</summary>
    Fan,

    /// <summary>Megahertz.</summary>
    Clock,

    /// <summary>Life left of a drive, in percent.</summary>
    Life,
}
