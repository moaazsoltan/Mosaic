namespace Mosaic.Core.Tests;

public sealed class SqliteLogStoreTests : IDisposable
{
    private static readonly DateOnly NewYear = new(2027, 1, 1);

    private readonly string path = Path.Combine(Path.GetTempPath(), $"mosaic-test-{Guid.NewGuid()}.db");
    private readonly LogColour good = new(Guid.NewGuid(), "Good", "#93C96F");
    private readonly LogColour bad = new(Guid.NewGuid(), "Kötü gün", "#F39477");
    private SqliteLogStore store;

    public SqliteLogStoreTests() => store = new SqliteLogStore(path);

    public void Dispose()
    {
        store.Dispose();
        File.Delete(path);
    }

    private void Reopen()
    {
        store.Dispose();
        store = new SqliteLogStore(path);
    }

    private PixelLog SaveLog(string title = "Mood")
    {
        // Colour ids are unique to a log, as they are in the app.
        var log = new PixelLog(Guid.NewGuid(), title,
            title == "Mood" ? [good, bad] : [new LogColour(Guid.NewGuid(), "Yes", "#4FC4BD")]);
        store.Save(log);
        return log;
    }

    private static DayEntry Entry(string note, params LogColour[] colours) => new([.. colours.Select(c => c.Id)], note);

    [Fact]
    public void Save_NewLog_IsThereAfterReopening()
    {
        var log = SaveLog("Ruh hâli 🌤");
        Reopen();

        var saved = Assert.Single(store.ListLogs());
        Assert.Equal((log.Id, log.Title), (saved.Id, saved.Title));
        Assert.Equal(log.Colours, saved.Colours);
    }

    [Fact]
    public void Save_OldestLogEdited_StaysFirstWithItsNewDetails()
    {
        var mood = SaveLog();
        SaveLog("Sleep");

        store.Save(mood with { Title = "My mood", Colours = [bad, good with { Name = "Great" }] });

        Assert.Equal(["My mood", "Sleep"], store.ListLogs().Select(log => log.Title));
        Assert.Equal(["Kötü gün", "Great"], store.ListLogs()[0].Colours.Select(colour => colour.Name));
    }

    [Fact]
    public void Save_ColourRemoved_ComesOffItsDays()
    {
        var log = SaveLog();
        store.SaveDay(log.Id, NewYear, Entry("", good, bad));

        store.Save(log with { Colours = [good] });

        Assert.Equal([good.Id], store.GetYear(log.Id, 2027)[NewYear].ColourIds);
    }

    [Fact]
    public void SaveDay_ColoursAndNote_AreThereAfterReopening()
    {
        var log = SaveLog();
        store.SaveDay(log.Id, NewYear, Entry("Long walk", bad, good));
        Reopen();

        var entry = store.GetYear(log.Id, 2027)[NewYear];

        Assert.Equal([bad.Id, good.Id], entry.ColourIds);
        Assert.Equal("Long walk", entry.Note);
    }

    [Fact]
    public void SaveDay_SecondTime_ReplacesTheFirst()
    {
        var log = SaveLog();
        store.SaveDay(log.Id, NewYear, Entry("First", good));

        store.SaveDay(log.Id, NewYear, Entry("", bad));

        var entry = store.GetYear(log.Id, 2027)[NewYear];
        Assert.Equal([bad.Id], entry.ColourIds);
        Assert.Equal("", entry.Note);
    }

    [Fact]
    public void GetYear_DaysAroundNewYearAndOtherLogs_ReturnsOnlyItsOwn()
    {
        var mood = SaveLog();
        var sleep = SaveLog("Sleep");
        store.SaveDay(mood.Id, new DateOnly(2026, 12, 31), Entry("", good));
        store.SaveDay(mood.Id, new DateOnly(2027, 12, 31), Entry("Only a note"));
        store.SaveDay(mood.Id, NewYear, DayEntry.Empty);
        store.SaveDay(sleep.Id, NewYear, new DayEntry([sleep.Colours[0].Id], ""));

        Assert.Equal([new DateOnly(2027, 12, 31)], store.GetYear(mood.Id, 2027).Keys);
    }

    [Fact]
    public void Delete_OneOfTwoLogs_TakesItsDaysAndLeavesTheOther()
    {
        var mood = SaveLog();
        SaveLog("Sleep");
        store.SaveDay(mood.Id, NewYear, Entry("Note", good));

        store.Delete(mood.Id);

        Assert.Equal("Sleep", Assert.Single(store.ListLogs()).Title);
        Assert.Empty(store.GetYear(mood.Id, 2027));
    }

    [Fact]
    public void SaveDay_LogDoesNotExist_SaysItFailedAndKeepsNothing()
    {
        var log = SaveLog();

        Assert.Throws<LogStoreException>(() => store.SaveDay(Guid.NewGuid(), NewYear, Entry("Note", good)));
        Assert.Empty(store.GetYear(log.Id, 2027));
    }
}
