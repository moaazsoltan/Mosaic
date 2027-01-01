namespace Mosaic.Core.Tests;

/// <summary>Valid habits for tests that only care about some of the details.</summary>
internal static class TestHabits
{
    public static Habit PlannedOn(params int[] weekdays) =>
        new(Guid.NewGuid(), "Read", weekdays.ToHashSet(), new TileStyle(0, 0));

    public static Habit Named(string name) => PlannedOn(0) with { Name = name };
}
