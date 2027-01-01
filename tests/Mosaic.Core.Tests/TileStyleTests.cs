namespace Mosaic.Core.Tests;

public class TileStyleTests
{
    [Theory]
    [InlineData(0, 0, 1, 1)]
    [InlineData(5, 2, 0, 3)] // Plum is the last colour, so start again at Cobalt
    [InlineData(2, 5, 3, 0)] // Waves is the last pattern, so start again at Star
    public void Next_AnyTile_MovesBothOnAndWrapsAround(int colour, int pattern, int nextColour, int nextPattern) =>
        Assert.Equal(new TileStyle(nextColour, nextPattern), new TileStyle(colour, pattern).Next());

    public static TheoryData<int, int> EveryTile()
    {
        var tiles = new TheoryData<int, int>();
        for (var colour = 0; colour < 6; colour++)
            for (var pattern = 0; pattern < 6; pattern++)
                tiles.Add(colour, pattern);
        return tiles;
    }

    [Theory]
    [MemberData(nameof(EveryTile))]
    public void ImageName_EveryColourAndPattern_HasAPicture(int colour, int pattern)
    {
        var name = new TileStyle(colour, pattern).ImageName;

        Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, "tiles", $"{name}.svg")), $"No picture {name}.svg");
    }

    [Fact]
    public void ImageName_TurquoisePetals_MatchesItsFile() =>
        Assert.Equal("petals_turquoise", new TileStyle(1, 1).ImageName);
}
