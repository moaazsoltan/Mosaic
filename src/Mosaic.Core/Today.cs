namespace Mosaic.Core;

public static class Today
{
    /// <summary>The date where the phone is, not in UTC, so late evening taps land on the right day.</summary>
    public static DateOnly GetToday(this TimeProvider clock) =>
        DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
}
