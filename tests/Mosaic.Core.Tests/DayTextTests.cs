using System.Globalization;

namespace Mosaic.Core.Tests;

public class DayTextTests
{
    private static readonly DateOnly NewYear = new(2027, 1, 1);

    [Fact]
    public void Format_SingleDigitMonthAndDay_PadsWithZeros() =>
        Assert.Equal("2027-01-01", DayText.Format(NewYear));

    [Fact]
    public void Format_PhoneUsesBuddhistCalendar_KeepsTheSameYear() =>
        InCulture("th-TH", () => Assert.Equal("2027-01-01", DayText.Format(NewYear)));

    [Fact]
    public void Parse_StoredText_ReturnsTheSameDay() =>
        Assert.Equal(NewYear, DayText.Parse("2027-01-01"));

    private static void InCulture(string name, Action check)
    {
        var original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(name);
        try { check(); }
        finally { CultureInfo.CurrentCulture = original; }
    }
}
