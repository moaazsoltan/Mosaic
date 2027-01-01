namespace Mosaic.Core.Tests;

public class MondayCalendarTests
{
    [Theory]
    [InlineData(2027, 1, 1, 4)] // Friday
    [InlineData(2027, 1, 4, 0)] // Monday
    [InlineData(2027, 1, 3, 6)] // Sunday
    public void WeekdayOf_AnyDay_CountsFromMondayAsZero(int year, int month, int day, int expected) =>
        Assert.Equal(expected, MondayCalendar.WeekdayOf(new DateOnly(year, month, day)));

    [Fact]
    public void DaysInMonth_LeapYearFebruary_ListsAll29DaysInOrder()
    {
        var days = MondayCalendar.DaysInMonth(2028, 2);

        Assert.Equal(29, days.Count);
        Assert.Equal(new DateOnly(2028, 2, 1), days[0]);
        Assert.Equal(new DateOnly(2028, 2, 29), days[^1]);
    }

    // The next two guard our choice of DateOnly. They come from the web version's tests.
    [Fact]
    public void AddDays_LastDayOfYear_MovesToNewYear() =>
        Assert.Equal(new DateOnly(2027, 1, 1), new DateOnly(2026, 12, 31).AddDays(1));

    [Fact]
    public void AddDays_BackOverClockChange_MovesExactlyOneDay() =>
        Assert.Equal(new DateOnly(2027, 3, 28), new DateOnly(2027, 3, 29).AddDays(-1));
}
