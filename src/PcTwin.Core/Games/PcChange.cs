namespace PcTwin.Core.Games;

/// <summary>Something that the user changed, such as a setting or a part.</summary>
public sealed record PcChange(DateTimeOffset At, string Label)
{
    public const int MaxLabelLength = 60;
}
