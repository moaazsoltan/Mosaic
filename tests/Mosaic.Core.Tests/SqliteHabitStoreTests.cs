namespace Mosaic.Core.Tests;

public sealed class SqliteHabitStoreTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"mosaic-test-{Guid.NewGuid()}.db");
    private SqliteHabitStore store;

    public SqliteHabitStoreTests() => store = new SqliteHabitStore(path);

    public void Dispose()
    {
        store.Dispose();
        File.Delete(path);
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
}
