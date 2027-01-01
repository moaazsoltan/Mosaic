namespace Mosaic.Core;

/// <summary>A tile's place in the colour and pattern lists. Both count from 0.</summary>
public sealed record TileStyle(int Colour, int Pattern)
{
    public const int ColourCount = 6;
    public const int PatternCount = 6;

    public TileStyle Next() => new((Colour + 1) % ColourCount, (Pattern + 1) % PatternCount);
}
