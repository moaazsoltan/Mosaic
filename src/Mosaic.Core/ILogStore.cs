namespace Mosaic.Core;

/// <summary>Where logs and their days are kept between visits. Failures throw <see cref="LogStoreException"/>.</summary>
public interface ILogStore
{
    /// <summary>Adds the log, or updates it. Colours no longer in it are also taken off its days.</summary>
    void Save(PixelLog log);

    /// <summary>Deletes the log and all its days. This cannot be undone.</summary>
    void Delete(Guid logId);

    /// <summary>All logs, oldest first.</summary>
    IReadOnlyList<PixelLog> ListLogs();

    /// <summary>Replaces what was recorded on that day.</summary>
    void SaveDay(Guid logId, DateOnly day, DayEntry entry);

    /// <summary>The year's recorded days. Days with nothing on them are left out.</summary>
    IReadOnlyDictionary<DateOnly, DayEntry> GetYear(Guid logId, int year);
}
