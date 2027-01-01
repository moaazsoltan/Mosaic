namespace Mosaic.Core;

/// <summary>Where habits are kept between visits.</summary>
public interface IHabitStore
{
    /// <summary>Adds the habit, or updates it if it was saved before.</summary>
    void Save(Habit habit);

    /// <summary>All habits, oldest first.</summary>
    IReadOnlyList<Habit> ListHabits();
}
