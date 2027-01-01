namespace Mosaic.Core.Tests;

public sealed class TodayScreenTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 1, 1); // a Friday

    private readonly SqliteHabitStore store = new(":memory:");

    private TodayScreen Screen => new(store, Today);

    public void Dispose() => store.Dispose();

    private Habit Save(Habit habit, params int[] daysAgoDone)
    {
        store.Save(habit);
        foreach (var daysAgo in daysAgoDone) store.LayTile(habit.Id, Today.AddDays(-daysAgo));
        return habit;
    }

    [Fact]
    public void DateText_NewYearsDay_IsWrittenInFull() =>
        Assert.Equal("Friday 1 January", Screen.DateText);

    [Fact]
    public void DayLabels_Friday_EndsWithToday() =>
        Assert.Equal(["Sa", "Su", "Mo", "Tu", "We", "Th", "Today"], Screen.DayLabels);

    [Fact]
    public void Summary_OneOfTwoHabitsDoneToday_CountsTheOther()
    {
        Save(TestHabits.PlannedOn(4), daysAgoDone: 0);
        Save(TestHabits.PlannedOn(4), daysAgoDone: 1);

        Assert.Equal("1 left today", Screen.Summary);
    }

    [Fact]
    public void StreakText_TwoDaysInARow_ShowsTheCount()
    {
        Save(TestHabits.PlannedOn(0, 1, 2, 3, 4, 5, 6), 0, 1);

        Assert.Equal("2 in a row", Assert.Single(Screen.Rows).StreakText);
    }

    [Fact]
    public void StreakText_OneDay_SaysHistory()
    {
        Save(TestHabits.PlannedOn(0, 1, 2, 3, 4, 5, 6), daysAgoDone: 0);

        Assert.Equal("History", Assert.Single(Screen.Rows).StreakText);
    }

    [Fact]
    public void Tiles_FridayOnlyHabitDoneToday_ShowTheWeekEndingToday()
    {
        Save(TestHabits.PlannedOn(4) with { Name = "Yoga", Tile = new TileStyle(1, 1) }, daysAgoDone: 0);

        var tiles = Assert.Single(Screen.Rows).Tiles;

        Assert.Equal(7, tiles.Count);
        Assert.Equal(
            new DayTile(Today.AddDays(-6), IsToday: false, IsPlanned: false, IsDone: false, "petals_turquoise", "Yoga, Saturday 26 December, not done"),
            tiles[0]);
        Assert.Equal(
            new DayTile(Today, IsToday: true, IsPlanned: true, IsDone: true, "petals_turquoise", "Yoga, today, done"),
            tiles[6]);
    }
}
