namespace Mosaic.Core;

/// <summary>How many planned days in a row a habit has been kept.</summary>
public static class Streak
{
    /// <summary>
    /// Counts backwards from today. Today does not break a streak until it is over.
    /// Unplanned days never break one, but count if done.
    /// </summary>
    public static int Count(Habit habit, IReadOnlySet<DateOnly> doneDays, DateOnly today)
    {
        if (doneDays.Count == 0) return 0;

        var firstDone = doneDays.Min();
        var count = 0;
        for (var day = today; day >= firstDone; day = day.AddDays(-1))
        {
            if (doneDays.Contains(day)) count++;
            else if (BreaksStreak(day)) break;
        }
        return count;

        bool BreaksStreak(DateOnly day) =>
            day != today && habit.IsPlannedOn(day);
    }
}
