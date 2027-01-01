namespace Mosaic.Core.Tests;

public class HabitTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void FindProblem_NameMissing_AsksForOne(string name) =>
        Assert.Equal("Give the habit a name.", TestHabits.Named(name).FindProblem());

    [Fact]
    public void FindProblem_NameOf60Characters_IsFine() =>
        Assert.Null(TestHabits.Named(new string('a', 60)).FindProblem());

    [Fact]
    public void FindProblem_NameOf61Characters_AsksForAShorterOne() =>
        Assert.Equal("Keep the name to 60 characters.", TestHabits.Named(new string('a', 61)).FindProblem());

    [Fact]
    public void Name_SpacesAroundIt_AreRemoved() =>
        Assert.Equal("Read for 10 minutes", TestHabits.Named("  Read for 10 minutes ").Name);

    [Fact]
    public void FindProblem_NoDaysPicked_AsksForOne() =>
        Assert.Equal("Pick at least one day.", TestHabits.PlannedOn().FindProblem());

    [Fact]
    public void CreateAfter_NoHabitsYet_StartsOnEveryDayWithTheFirstTile()
    {
        var habit = Habit.CreateAfter(null);

        Assert.Equal([0, 1, 2, 3, 4, 5, 6], habit.PlannedWeekdays.Order());
        Assert.Equal(new TileStyle(0, 0), habit.Tile);
    }

    [Fact]
    public void CreateAfter_NewestHabit_TakesTheTileAfterIt()
    {
        var newest = TestHabits.PlannedOn(0) with { Tile = new TileStyle(2, 2) };

        Assert.Equal(new TileStyle(3, 3), Habit.CreateAfter(newest).Tile);
    }
}
