namespace Mosaic.Core;

/// <param name="PlannedWeekdays">0 is Monday and 6 is Sunday.</param>
public sealed record Habit(Guid Id, IReadOnlySet<int> PlannedWeekdays)
{
    public bool IsPlannedOn(DateOnly day) => PlannedWeekdays.Contains(HabitCalendar.WeekdayOf(day));
}
