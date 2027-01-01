namespace Mosaic.Core;

/// <summary>One habit's row on the Today screen.</summary>
public sealed class HabitRow(Habit habit, IReadOnlySet<DateOnly> doneDays, IEnumerable<DateOnly> days, DateOnly today)
{
    public string Name => habit.Name;

    public string StreakText
    {
        get
        {
            var streak = Streak.Count(habit, doneDays, today);
            return streak > 1 ? $"{streak} in a row" : "History";
        }
    }

    public IReadOnlyList<DayTile> Tiles => [.. days.Select(CreateTile)];

    private DayTile CreateTile(DateOnly day)
    {
        var isDone = doneDays.Contains(day);
        var when = day == today ? "today" : DayText.FormatLong(day);
        return new DayTile(day, day == today, habit.IsPlannedOn(day), isDone, habit.Tile.ImageName,
            $"{Name}, {when}, {(isDone ? "done" : "not done")}");
    }
}
