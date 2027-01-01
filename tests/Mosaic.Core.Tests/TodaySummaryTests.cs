namespace Mosaic.Core.Tests;

public class TodaySummaryTests
{
    private const int Friday = 4, Saturday = 5;
    private static readonly DateOnly Today = new(2027, 1, 1); // a Friday

    private static Habit PlannedOn(params int[] weekdays) => new(Guid.NewGuid(), weekdays.ToHashSet());

    private static HashSet<Guid> Done(params Habit[] habits) => [.. habits.Select(habit => habit.Id)];

    [Fact]
    public void For_NoHabits_IsBlank() =>
        Assert.Equal("", TodaySummary.For([], Done(), Today));

    [Fact]
    public void For_SomePlannedHabitsNotDone_CountsOnlyThose()
    {
        var done = PlannedOn(Friday);

        Assert.Equal("2 left today", TodaySummary.For([done, PlannedOn(Friday), PlannedOn(Friday)], Done(done), Today));
    }

    [Fact]
    public void For_HabitNotPlannedToday_IsNotCountedAsLeft() =>
        Assert.Equal("1 left today", TodaySummary.For([PlannedOn(Friday), PlannedOn(Saturday)], Done(), Today));

    [Fact]
    public void For_EveryPlannedHabitDone_SaysAllDone()
    {
        var done = PlannedOn(Friday);

        Assert.Equal("All done for today", TodaySummary.For([done, PlannedOn(Saturday)], Done(done), Today));
    }

    [Fact]
    public void For_NoHabitPlannedToday_SaysNothingPlanned() =>
        Assert.Equal("Nothing planned today", TodaySummary.For([PlannedOn(Saturday)], Done(), Today));
}
