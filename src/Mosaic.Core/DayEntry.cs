namespace Mosaic.Core;

/// <summary>What was recorded on one day: its colours, in the order they were picked, and a note.</summary>
public sealed record DayEntry(IReadOnlyList<Guid> ColourIds, string Note)
{
    public const int MaxColours = 4;

    public static DayEntry Empty { get; } = new([], "");

    public bool IsFull => ColourIds.Count >= MaxColours;

    /// <summary>Adds the colour, or takes it away if the day already has it. A full day takes no more.</summary>
    public DayEntry Toggle(Guid colourId)
    {
        if (ColourIds.Contains(colourId)) return this with { ColourIds = [.. ColourIds.Where(id => id != colourId)] };
        return IsFull ? this : this with { ColourIds = [.. ColourIds, colourId] };
    }
}
