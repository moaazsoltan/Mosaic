namespace Mosaic.Core.Tests;

public class PixelLogTests
{
    private static readonly LogColour Good = new(Guid.NewGuid(), "Good", "#93C96F");

    private static string? ProblemWith(string title, params LogColour[] colours) =>
        new PixelLog(Guid.NewGuid(), title, colours).FindProblem();

    [Fact]
    public void FindProblem_TitleAndNamedColour_IsFine() => Assert.Null(ProblemWith("Mood 🌤", Good));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void FindProblem_NoTitle_AsksForOne(string title) =>
        Assert.Equal("Give the log a name.", ProblemWith(title, Good));

    [Fact]
    public void FindProblem_NoColours_AsksForOne() => Assert.Equal("Add at least one colour.", ProblemWith("Mood"));

    [Fact]
    public void FindProblem_ColourWithoutName_AsksForIt() =>
        Assert.Equal("Give every colour a name.", ProblemWith("Mood", Good, Good with { Name = " " }));
}
