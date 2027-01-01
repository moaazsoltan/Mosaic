namespace Mosaic.Core.Tests;

public class DayEntryTests
{
    private static readonly Guid A = Guid.NewGuid(), B = Guid.NewGuid();

    [Fact]
    public void Toggle_TwoColours_KeepsTheOrderPicked() =>
        Assert.Equal([B, A], DayEntry.Empty.Toggle(B).Toggle(A).ColourIds);

    [Fact]
    public void Toggle_ColourAlreadyThere_TakesItAway() =>
        Assert.Equal([B], DayEntry.Empty.Toggle(A).Toggle(B).Toggle(A).ColourIds);

    [Fact]
    public void Toggle_FifthColour_IsNotAdded()
    {
        var full = Enumerable.Range(0, 4).Aggregate(DayEntry.Empty, (entry, _) => entry.Toggle(Guid.NewGuid()));

        Assert.True(full.IsFull);
        Assert.Equal(full.ColourIds, full.Toggle(A).ColourIds);
    }

    [Fact]
    public void Toggle_DayWithNote_KeepsTheNote() =>
        Assert.Equal("Rain", (DayEntry.Empty with { Note = "Rain" }).Toggle(A).Note);
}
