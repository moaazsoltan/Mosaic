using System.Globalization;

namespace Mosaic.Core;

/// <summary>Everything the Today screen shows, read from the store once. Make a new one to refresh.</summary>
public sealed class TodayScreen
{
    private const int DaysShown = 7;

    public TodayScreen(IHabitStore store, DateOnly today)
    {
        var days = Enumerable.Range(1 - DaysShown, DaysShown).Select(today.AddDays).ToList();
        var habits = store.ListHabits();
        var doneDays = habits.ToDictionary(habit => habit.Id, habit => store.GetDoneDays(habit.Id));
        var doneToday = habits.Select(habit => habit.Id).Where(id => doneDays[id].Contains(today)).ToHashSet();

        DateText = DayText.FormatLong(today);
        Summary = TodaySummary.For(habits, doneToday, today);
        DayLabels = [.. days.Select(day => LabelFor(day, today))];
        Rows = [.. habits.Select(habit => new HabitRow(habit, doneDays[habit.Id], days, today))];
    }

    public string DateText { get; }

    public string Summary { get; }

    public IReadOnlyList<string> DayLabels { get; }

    public IReadOnlyList<HabitRow> Rows { get; }

    public bool HasHabits => Rows.Count > 0;

    private static string LabelFor(DateOnly day, DateOnly today) =>
        day == today ? "Today" : day.ToString("ddd", CultureInfo.InvariantCulture)[..2];
}
