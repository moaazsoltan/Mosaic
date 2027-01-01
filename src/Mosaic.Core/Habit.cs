namespace Mosaic.Core;

/// <param name="PlannedWeekdays">0 is Monday and 6 is Sunday.</param>
public sealed record Habit(Guid Id, string Name, IReadOnlySet<int> PlannedWeekdays, TileStyle Tile)
{
    public const int MaxNameLength = 60;

    // Trimmed here, so no screen has to remember to do it.
    public string Name { get; init => field = value.Trim(); } = Name.Trim();

    public bool IsPlannedOn(DateOnly day) => PlannedWeekdays.Contains(HabitCalendar.WeekdayOf(day));

    /// <summary>What to fix before saving, or null when the habit is fine.</summary>
    public string? FindProblem()
    {
        if (Name.Length == 0) return "Give the habit a name.";
        if (Name.Length > MaxNameLength) return $"Keep the name to {MaxNameLength} characters.";
        if (PlannedWeekdays.Count == 0) return "Pick at least one day.";
        return null;
    }

    /// <summary>A blank habit to fill in, planned for every day.</summary>
    /// <param name="newest">The habit added last, or null if there are none.</param>
    public static Habit CreateAfter(Habit? newest) =>
        new(Guid.NewGuid(), "", Enumerable.Range(0, 7).ToHashSet(), newest?.Tile.Next() ?? new TileStyle(0, 0));
}
