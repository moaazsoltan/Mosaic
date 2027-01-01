namespace Mosaic.Core;

/// <summary>Where habits and their tiles are kept between visits.</summary>
public interface IHabitStore
{
    /// <summary>Adds the habit, or updates it if it was saved before.</summary>
    void Save(Habit habit);

    /// <summary>Deletes the habit and its whole history. This cannot be undone.</summary>
    void Delete(Guid habitId);

    /// <summary>All habits, oldest first.</summary>
    IReadOnlyList<Habit> ListHabits();

    /// <summary>Marks the habit as done on that day.</summary>
    void LayTile(Guid habitId, DateOnly day);

    /// <summary>Marks the habit as not done on that day.</summary>
    void RemoveTile(Guid habitId, DateOnly day);

    /// <summary>Every day the habit was done.</summary>
    IReadOnlySet<DateOnly> GetDoneDays(Guid habitId);
}
