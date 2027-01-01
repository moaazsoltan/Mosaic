namespace Mosaic.Core.Tests;

public class TextContrastTests
{
    [Theory]
    [InlineData("#000000", true)]
    [InlineData("#2447A8", true)]  // cobalt
    [InlineData("#C43D2C", true)]  // tomato
    [InlineData("#FFFFFF", false)]
    [InlineData("#FFFF00", false)] // pure yellow: looks light, though only half as "light" as white by simple measures
    [InlineData("#F39477", false)] // coral
    public void NeedsWhiteText_Colour_PicksTheReadableOne(string hex, bool expected) =>
        Assert.Equal(expected, TextContrast.NeedsWhiteText(hex));
}
