namespace Mosaic.Core;

/// <summary>A tile's place in the colour and pattern lists. Both count from 0.</summary>
public sealed record TileStyle(int Colour, int Pattern)
{
    public static IReadOnlyList<string> ColourNames { get; } =
        ["Cobalt", "Turquoise", "Tomato", "Mustard", "Leaf", "Plum"];

    public static IReadOnlyList<string> PatternNames { get; } =
        ["Star", "Petals", "Pinwheel", "Diamond", "Arches", "Waves"];

    /// <summary>The tile's picture in the app, without its file ending.</summary>
    public string ImageName =>
        $"{PatternNames[Pattern]}_{ColourNames[Colour]}".ToLowerInvariant();

    public TileStyle Next() => new((Colour + 1) % ColourNames.Count, (Pattern + 1) % PatternNames.Count);
}
