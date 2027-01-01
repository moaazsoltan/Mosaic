using System.Globalization;

namespace Mosaic.Core;

/// <summary>Turns a day into the YYYY-MM-DD text kept in the database, and back.</summary>
public static class DayText
{
    private const string Pattern = "yyyy-MM-dd";

    public static string Format(DateOnly day) => day.ToString(Pattern, CultureInfo.InvariantCulture);

    public static DateOnly Parse(string text) =>
        DateOnly.ParseExact(text, Pattern, CultureInfo.InvariantCulture);
}
