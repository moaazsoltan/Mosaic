namespace Mosaic.Core.Tests;

public class StreakTests
{
    private static readonly Habit EveryDay = new(Guid.NewGuid(), new HashSet<int> { 0, 1, 2, 3, 4, 5, 6 });
    private static readonly Habit MondayToFriday = new(Guid.NewGuid(), new HashSet<int> { 0, 1, 2, 3, 4 });
    private static readonly DateOnly NewYear = new(2027, 1, 1); // a Friday

    private static HashSet<DateOnly> Done(params string[] days) => [.. days.Select(DayText.Parse)];

    [Fact]
    public void Count_DoneEveryDayUpToToday_CountsThemAll() =>
        Assert.Equal(3, Streak.Count(EveryDay, Done("2026-12-30", "2026-12-31", "2027-01-01"), NewYear));

    [Fact]
    public void Count_PlannedDayMissed_StopsAtTheGap() =>
        Assert.Equal(2, Streak.Count(EveryDay, Done("2026-12-29", "2026-12-31", "2027-01-01"), NewYear));

    [Fact]
    public void Count_TodayNotDoneYet_KeepsTheStreak() =>
        Assert.Equal(2, Streak.Count(EveryDay, Done("2026-12-30", "2026-12-31"), NewYear));

    [Fact]
    public void Count_WeekendNotPlanned_JoinsFridayAndMonday() =>
        Assert.Equal(2, Streak.Count(MondayToFriday, Done("2027-01-01", "2027-01-04"), new DateOnly(2027, 1, 4)));

    [Fact]
    public void Count_UnplannedDayDone_CountsIt() =>
        Assert.Equal(3, Streak.Count(MondayToFriday, Done("2027-01-01", "2027-01-02", "2027-01-04"), new DateOnly(2027, 1, 4)));

    [Fact]
    public void Count_NothingDoneYet_IsZero() =>
        Assert.Equal(0, Streak.Count(EveryDay, Done(), NewYear));
}
