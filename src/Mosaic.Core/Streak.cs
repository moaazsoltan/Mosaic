namespace Mosaic.Core;

/// <summary>How many planned days in a row a habit has been kept.</summary>
public static class Streak
{
    /// <summary>
    /// Counts backwards from today. Today does not break a streak until it is over.
    /// Unplanned days never break one, but count if done.
    /// </summary>
    /// <param name="plannedWeekdays">0 is Monday and 6 is Sunday.</param>
    public static int Count(IReadOnlySet<int> plannedWeekdays, IReadOnlySet<DateOnly> doneDays, DateOnly today)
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
            day != today && plannedWeekdays.Contains(HabitCalendar.WeekdayOf(day));
    }
}
