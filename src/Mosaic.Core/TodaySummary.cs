namespace Mosaic.Core;

/// <summary>The line under the date on the Today screen.</summary>
public static class TodaySummary
{
    public static string For(IReadOnlyCollection<Habit> habits, IReadOnlySet<Guid> doneToday, DateOnly today)
    {
        if (habits.Count == 0) return "";

        var planned = habits.Where(habit => habit.IsPlannedOn(today)).ToList();
        if (planned.Count == 0) return "Nothing planned today";

        var left = planned.Count(habit => !doneToday.Contains(habit.Id));
        return left == 0 ? "All done for today" : $"{left} left today";
    }
}
