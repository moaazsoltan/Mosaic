namespace Mosaic.Core.Tests;

public class TodayTests
{
    [Theory]
    [InlineData(-5, 23)] // already tomorrow in UTC
    [InlineData(3, 1)]   // still yesterday in UTC
    public void GetToday_NearMidnight_IsThePhonesOwnDate(int hoursFromUtc, int hour)
    {
        var clock = new StoppedClock(new DateTimeOffset(2027, 1, 1, hour, 30, 0, TimeSpan.FromHours(hoursFromUtc)));

        Assert.Equal(new DateOnly(2027, 1, 1), clock.GetToday());
    }
}
