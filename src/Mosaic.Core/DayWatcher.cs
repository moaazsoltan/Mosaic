namespace Mosaic.Core;

/// <summary>Notices when the phone's date changes while the app is open.</summary>
public sealed class DayWatcher(TimeProvider clock)
{
    private DateOnly lastSeen = clock.GetToday();

    /// <summary>True once for each change of date since the last time it was asked.</summary>
    public bool IsNewDay()
    {
        var today = clock.GetToday();
        if (today == lastSeen) return false;
        lastSeen = today;
        return true;
    }
}
