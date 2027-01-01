namespace Mosaic.Core;

/// <summary>Something followed through the year, with one pixel per day.</summary>
public sealed record PixelLog(Guid Id, string Title, IReadOnlyList<LogColour> Colours)
{
    public const int MaxTitleLength = 40;
    public const int MaxColourNameLength = 30;

    /// <summary>What to fix before saving, or null when the log is fine.</summary>
    public string? FindProblem()
    {
        if (string.IsNullOrWhiteSpace(Title)) return "Give the log a name.";
        if (Colours.Count == 0) return "Add at least one colour.";
        if (Colours.Any(colour => string.IsNullOrWhiteSpace(colour.Name))) return "Give every colour a name.";
        return null;
    }
}
