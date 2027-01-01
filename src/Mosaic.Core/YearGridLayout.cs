namespace Mosaic.Core;

/// <summary>Where each day sits in the year grid: a column per month and a row per day.</summary>
public sealed class YearGridLayout(double width)
{
    public const double LabelWidth = 22;
    public const double HeaderHeight = 20;
    public const double Gap = 3;
    private const int Months = 12, Days = 31;

    /// <summary>From one pixel's left edge to the next one's.</summary>
    public double Pitch => (width - LabelWidth) / Months;

    public double PixelSize => Pitch - Gap;

    public double Height => HeaderHeight + Days * Pitch;

    public (double X, double Y) PositionOf(DateOnly day) =>
        (LabelWidth + (day.Month - 1) * Pitch, HeaderHeight + (day.Day - 1) * Pitch);

    /// <summary>The day at a point, or null for labels and dates that do not exist.</summary>
    public DateOnly? DayAt(double x, double y, int year)
    {
        var month = (int)Math.Floor((x - LabelWidth) / Pitch) + 1;
        var day = (int)Math.Floor((y - HeaderHeight) / Pitch) + 1;
        if (month is < 1 or > Months || day < 1 || day > DateTime.DaysInMonth(year, month)) return null;
        return new DateOnly(year, month, day);
    }
}
