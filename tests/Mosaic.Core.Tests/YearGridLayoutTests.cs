namespace Mosaic.Core.Tests;

public class YearGridLayoutTests
{
    private readonly YearGridLayout layout = new(262); // 20 per day, so sums are easy

    [Theory]
    [InlineData(1, 1, 22, 20)]
    [InlineData(12, 31, 242, 620)]
    public void PositionOf_Day_PutsMonthsAcrossAndDaysDown(int month, int day, double x, double y) =>
        Assert.Equal((x, y), layout.PositionOf(new DateOnly(2027, month, day)));

    [Fact]
    public void DayAt_MiddleOfEveryDay_FindsThatDay()
    {
        for (var day = new DateOnly(2028, 1, 1); day.Year == 2028; day = day.AddDays(1))
        {
            var (x, y) = layout.PositionOf(day);
            Assert.Equal(day, layout.DayAt(x + 8, y + 8, 2028));
        }
    }

    [Theory]
    [InlineData(10, 30)]   // day numbers
    [InlineData(30, 10)]   // month letters
    [InlineData(50, 610)]  // 30 February
    [InlineData(300, 30)]  // past December
    [InlineData(30, 700)]  // below day 31
    public void DayAt_NoDayThere_IsNull(double x, double y) => Assert.Null(layout.DayAt(x, y, 2027));
}
