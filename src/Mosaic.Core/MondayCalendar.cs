namespace Mosaic.Core;

/// <summary>Weekdays and months the way Mosaic shows them.</summary>
public static class MondayCalendar
{
    /// <summary>Monday is 0 and Sunday is 6. .NET itself starts the week on Sunday.</summary>
    public static int WeekdayOf(DateOnly day) => ((int)day.DayOfWeek + 6) % 7;

    /// <param name="year">Four-digit year.</param>
    /// <param name="month">1 is January.</param>
    public static IReadOnlyList<DateOnly> DaysInMonth(int year, int month) =>
        [.. Enumerable.Range(1, DateTime.DaysInMonth(year, month)).Select(day => new DateOnly(year, month, day))];
}
