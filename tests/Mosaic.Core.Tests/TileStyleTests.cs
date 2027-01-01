namespace Mosaic.Core.Tests;

public class TileStyleTests
{
    [Theory]
    [InlineData(0, 0, 1, 1)]
    [InlineData(5, 2, 0, 3)] // Plum is the last colour, so start again at Cobalt
    [InlineData(2, 5, 3, 0)] // Waves is the last pattern, so start again at Star
    public void Next_AnyTile_MovesBothOnAndWrapsAround(int colour, int pattern, int nextColour, int nextPattern) =>
        Assert.Equal(new TileStyle(nextColour, nextPattern), new TileStyle(colour, pattern).Next());
}
