using System.Globalization;
using System.Text.RegularExpressions;

namespace PcTwin.Core.Configuration;

/// <summary>Finds the speed hidden in the part number of a memory stick.</summary>
internal static partial class MemoryPartNumber
{
    private static readonly int[] _knownSpeeds =
    [
        2133, 2400, 2666, 2800, 2933, 3000, 3200, 3333, 3466, 3600, 3733, 3800, 4000, 4133, 4266, 4400, 4600,
        4800, 5200, 5600, 6000, 6200, 6400, 6600, 6800, 7200, 7600, 8000, 8200, 8400,
    ];

    /// <summary>Null when the part number says nothing: a guess would create a false problem.</summary>
    public static int? FindSpeed(string partNumber)
    {
        ArgumentNullException.ThrowIfNull(partNumber);

        // Kingston only writes the first two digits: KF432C16BB/8 is 3200 MT/s.
        if (KingstonSpeed().Match(partNumber) is { Success: true } kingston)
        {
            var hundreds = Parse(kingston.Groups["hundreds"].Value);
            return _knownSpeeds.Where(speed => speed / 100 == hundreds).Cast<int?>().FirstOrDefault();
        }

        // Others write it whole: CMK16GX4M2B3200C16, F4-3600C18-8GVK.
        return FourDigits().Matches(partNumber)
            .Select(match => (int?)Parse(match.Value))
            .FirstOrDefault(speed => _knownSpeeds.Contains(speed!.Value));
    }

    private static int Parse(string digits) => int.Parse(digits, CultureInfo.InvariantCulture);

    [GeneratedRegex(@"^(?:KF|HX)[45](?<hundreds>\d{2})", RegexOptions.CultureInvariant)]
    private static partial Regex KingstonSpeed();

    [GeneratedRegex(@"(?<!\d)\d{4}(?!\d)", RegexOptions.CultureInvariant)]
    private static partial Regex FourDigits();
}
