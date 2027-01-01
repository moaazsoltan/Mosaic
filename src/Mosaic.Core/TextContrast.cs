using System.Globalization;

namespace Mosaic.Core;

/// <summary>Picks readable text for the colours people choose.</summary>
public static class TextContrast
{
    private static readonly double InkBrightness = Brightness("#15284A");

    /// <summary>Whether white stands out more than dark ink (#15284A) on this colour.</summary>
    public static bool NeedsWhiteText(string hex)
    {
        // The web's contrast formula (WCAG): the lighter brightness over the darker, each plus 0.05.
        var background = Brightness(hex) + 0.05;
        return 1.05 / background > background / (InkBrightness + 0.05);
    }

    /// <summary>How bright the eye sees a colour: 0 is black, 1 is white. Green counts most, blue least.</summary>
    private static double Brightness(string hex) =>
        0.2126 * Channel(hex, 1) + 0.7152 * Channel(hex, 3) + 0.0722 * Channel(hex, 5);

    private static double Channel(string hex, int start)
    {
        var value = int.Parse(hex.AsSpan(start, 2), NumberStyles.HexNumber) / 255.0;
        return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    }
}
