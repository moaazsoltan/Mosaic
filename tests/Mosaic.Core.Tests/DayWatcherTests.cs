namespace Mosaic.Core.Tests;

public class DayWatcherTests
{
    private static readonly DateTimeOffset JustBeforeMidnight = new(2027, 1, 1, 23, 59, 59, TimeSpan.FromHours(3));

    private readonly StoppedClock clock = new(JustBeforeMidnight);
    private readonly DayWatcher watcher;

    public DayWatcherTests() => watcher = new DayWatcher(clock);

    [Fact]
    public void IsNewDay_SameDay_IsFalse() => Assert.False(watcher.IsNewDay());

    [Fact]
    public void IsNewDay_MidnightPasses_IsTrueOnce()
    {
        clock.Now = JustBeforeMidnight.AddSeconds(1);

        Assert.True(watcher.IsNewDay());
        Assert.False(watcher.IsNewDay());
    }

    [Fact]
    public void IsNewDay_DateSetBack_IsTrue()
    {
        clock.Now = JustBeforeMidnight.AddDays(-1);

        Assert.True(watcher.IsNewDay());
    }
}
