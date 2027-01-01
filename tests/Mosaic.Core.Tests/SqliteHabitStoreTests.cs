using Microsoft.Data.Sqlite;

namespace Mosaic.Core.Tests;

public sealed class SqliteHabitStoreTests : IDisposable
{
    private static readonly DateOnly NewYear = new(2027, 1, 1);

    private readonly string path = Path.Combine(Path.GetTempPath(), $"mosaic-test-{Guid.NewGuid()}.db");
    private SqliteHabitStore store;

    public SqliteHabitStoreTests() => store = new SqliteHabitStore(path);

    public void Dispose()
    {
        store.Dispose();
        File.Delete(path);
    }

    private Guid SaveHabit(string name)
    {
        var habit = TestHabits.Named(name);
        store.Save(habit);
        return habit.Id;
    }

    [Fact]
    public void Save_NewHabit_KeepsEveryDetail()
    {
        var id = Guid.NewGuid();

        store.Save(new Habit(id, "Su iç, günde sekiz bardak ğşı", new HashSet<int> { 0, 2, 6 }, new TileStyle(3, 5)));

        var saved = Assert.Single(store.ListHabits());
        Assert.Equal(id, saved.Id);
        Assert.Equal("Su iç, günde sekiz bardak ğşı", saved.Name);
        Assert.Equal([0, 2, 6], saved.PlannedWeekdays.Order());
        Assert.Equal(new TileStyle(3, 5), saved.Tile);
    }

    [Fact]
    public void Save_HabitSavedBefore_UpdatesIt()
    {
        var habit = TestHabits.Named("Read");
        store.Save(habit);

        store.Save(habit with { Name = "Read for 10 minutes" });

        Assert.Equal("Read for 10 minutes", Assert.Single(store.ListHabits()).Name);
    }

    [Fact]
    public void ListHabits_OldestHabitEdited_StaysFirst()
    {
        var oldest = TestHabits.Named("Read");
        store.Save(oldest);
        store.Save(TestHabits.Named("Yoga"));

        store.Save(oldest with { Name = "Read more" });

        Assert.Equal(["Read more", "Yoga"], store.ListHabits().Select(habit => habit.Name));
    }

    [Fact]
    public void ListHabits_DatabaseReopened_StillHasThem()
    {
        store.Save(TestHabits.Named("Read"));
        store.Dispose();

        store = new SqliteHabitStore(path);

        Assert.Equal("Read", Assert.Single(store.ListHabits()).Name);
    }

    [Fact]
    public void LayTile_DatabaseReopened_DayIsStillDone()
    {
        var habit = SaveHabit("Read");
        store.LayTile(habit, NewYear);
        store.Dispose();

        store = new SqliteHabitStore(path);

        Assert.Equal([NewYear], store.GetDoneDays(habit));
    }

    [Fact]
    public void GetDoneDays_TwoHabits_KeepsTheirDaysSeparate()
    {
        var read = SaveHabit("Read");
        var yoga = SaveHabit("Yoga");

        store.LayTile(read, NewYear);

        Assert.Empty(store.GetDoneDays(yoga));
    }

    [Fact]
    public void LayTile_AlreadyLaid_StaysDoneOnce()
    {
        var habit = SaveHabit("Read");
        store.LayTile(habit, NewYear);

        store.LayTile(habit, NewYear);

        Assert.Equal([NewYear], store.GetDoneDays(habit));
    }

    [Fact]
    public void RemoveTile_LaidTile_RemovesOnlyThatHabitAndDay()
    {
        var read = SaveHabit("Read");
        var yoga = SaveHabit("Yoga");
        store.LayTile(read, NewYear);
        store.LayTile(read, NewYear.AddDays(-1));
        store.LayTile(yoga, NewYear);

        store.RemoveTile(read, NewYear);

        Assert.Equal([NewYear.AddDays(-1)], store.GetDoneDays(read));
        Assert.Equal([NewYear], store.GetDoneDays(yoga));
    }

    [Fact]
    public void Delete_OneOfTwoHabits_LeavesTheOther()
    {
        var read = SaveHabit("Read");
        SaveHabit("Yoga");

        store.Delete(read);

        Assert.Equal("Yoga", Assert.Single(store.ListHabits()).Name);
    }

    [Fact]
    public void LayTile_HabitDoesNotExist_IsRefused() =>
        Assert.Throws<SqliteException>(() => store.LayTile(Guid.NewGuid(), NewYear));

    [Fact]
    public void Delete_HabitWithTiles_RemovesOnlyItsOwnHistory()
    {
        var read = SaveHabit("Read");
        var yoga = SaveHabit("Yoga");
        store.LayTile(read, NewYear);
        store.LayTile(yoga, NewYear);

        store.Delete(read);

        Assert.Empty(store.GetDoneDays(read));
        Assert.Equal([NewYear], store.GetDoneDays(yoga));
    }
}
