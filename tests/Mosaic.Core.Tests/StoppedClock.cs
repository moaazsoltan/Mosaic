namespace Mosaic.Core.Tests;

/// <summary>A clock that always shows the same local time.</summary>
internal sealed class StoppedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now.ToUniversalTime();

    public override TimeZoneInfo LocalTimeZone =>
        TimeZoneInfo.CreateCustomTimeZone("test", now.Offset, "test", "test");
}
