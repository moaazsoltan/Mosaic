using Microsoft.Data.Sqlite;

namespace Mosaic.Core;

/// <summary>Keeps logs and their days in one SQLite file on the phone.</summary>
public sealed class SqliteLogStore : ILogStore, IDisposable
{
    private readonly SqliteConnection connection;

    public SqliteLogStore(string path)
    {
        var options = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Pooling = false, // pooling would keep the file open after Dispose
            ForeignKeys = true, // makes the database enforce the REFERENCES rules below
        };
        connection = new SqliteConnection(options.ToString());
        connection.Open();
        CreateTables();
    }

    public void Save(PixelLog log) => InTransaction(() =>
    {
        // An update keeps the row's position, so an edited log stays where it was.
        Execute("INSERT INTO log (id, title) VALUES ($id, $title) ON CONFLICT (id) DO UPDATE SET title = excluded.title",
            ("$id", log.Id), ("$title", log.Title.Trim()));

        foreach (var removed in ReadColours(log.Id).Where(old => log.Colours.All(colour => colour.Id != old.Id)))
            Execute("DELETE FROM colour WHERE id = $id", ("$id", removed.Id));

        for (var i = 0; i < log.Colours.Count; i++)
        {
            Execute("""
                INSERT INTO colour (id, log_id, position, name, hex) VALUES ($id, $log, $position, $name, $hex)
                ON CONFLICT (id) DO UPDATE SET position = excluded.position, name = excluded.name, hex = excluded.hex
                """,
                ("$id", log.Colours[i].Id), ("$log", log.Id), ("$position", i),
                ("$name", log.Colours[i].Name.Trim()), ("$hex", log.Colours[i].Hex));
        }
    });

    public void Delete(Guid logId) => Guard(() => Execute("DELETE FROM log WHERE id = $id", ("$id", logId)));

    public IReadOnlyList<PixelLog> ListLogs() => Guard(() =>
        Read("SELECT id, title FROM log ORDER BY position", row => (Id: Guid.Parse(row.GetString(0)), Title: row.GetString(1)))
            .Select(log => new PixelLog(log.Id, log.Title, ReadColours(log.Id)))
            .ToList());

    public void SaveDay(Guid logId, DateOnly day, DayEntry entry) => InTransaction(() =>
    {
        (string, object)[] key = [("$log", logId), ("$day", DayText.Format(day))];
        Execute("DELETE FROM mark WHERE log_id = $log AND day = $day", key);
        Execute("DELETE FROM note WHERE log_id = $log AND day = $day", key);

        if (entry.Note.Trim() is { Length: > 0 } note)
            Execute("INSERT INTO note (log_id, day, text) VALUES ($log, $day, $text)", [.. key, ("$text", note)]);

        for (var i = 0; i < entry.ColourIds.Count; i++)
            Execute("INSERT INTO mark (log_id, day, colour_id, position) VALUES ($log, $day, $colour, $position)",
                [.. key, ("$colour", entry.ColourIds[i]), ("$position", i)]);
    });

    public IReadOnlyDictionary<DateOnly, DayEntry> GetYear(Guid logId, int year) => Guard(() =>
    {
        // Days are YYYY-MM-DD text, so text order is date order.
        (string, object)[] range =
        [
            ("$log", logId), ("$first", DayText.Format(new DateOnly(year, 1, 1))), ("$last", DayText.Format(new DateOnly(year, 12, 31))),
        ];
        var marks = Read(
            "SELECT day, colour_id FROM mark WHERE log_id = $log AND day BETWEEN $first AND $last ORDER BY day, position",
            row => (Day: DayText.Parse(row.GetString(0)), Colour: Guid.Parse(row.GetString(1))), range);
        var notes = Read(
            "SELECT day, text FROM note WHERE log_id = $log AND day BETWEEN $first AND $last",
            row => (Day: DayText.Parse(row.GetString(0)), Text: row.GetString(1)), range);

        var days = marks.GroupBy(mark => mark.Day)
            .ToDictionary(group => group.Key, group => new DayEntry([.. group.Select(mark => mark.Colour)], ""));
        foreach (var note in notes)
            days[note.Day] = days.GetValueOrDefault(note.Day, DayEntry.Empty) with { Note = note.Text };
        return days;
    });

    public void Dispose() => connection.Dispose();

    private void CreateTables() => Execute("""
        CREATE TABLE IF NOT EXISTS log (
            position INTEGER PRIMARY KEY AUTOINCREMENT, -- the order logs were added
            id TEXT NOT NULL UNIQUE,
            title TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS colour (
            id TEXT PRIMARY KEY NOT NULL,
            log_id TEXT NOT NULL REFERENCES log (id) ON DELETE CASCADE,
            position INTEGER NOT NULL,
            name TEXT NOT NULL,
            hex TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS mark ( -- one colour on one day
            log_id TEXT NOT NULL REFERENCES log (id) ON DELETE CASCADE,
            day TEXT NOT NULL, -- YYYY-MM-DD
            colour_id TEXT NOT NULL REFERENCES colour (id) ON DELETE CASCADE,
            position INTEGER NOT NULL,
            PRIMARY KEY (log_id, day, colour_id));
        CREATE TABLE IF NOT EXISTS note (
            log_id TEXT NOT NULL REFERENCES log (id) ON DELETE CASCADE,
            day TEXT NOT NULL,
            text TEXT NOT NULL,
            PRIMARY KEY (log_id, day));
        """);

    private List<LogColour> ReadColours(Guid logId) => Read(
        "SELECT id, name, hex FROM colour WHERE log_id = $log ORDER BY position",
        row => new LogColour(Guid.Parse(row.GetString(0)), row.GetString(1), row.GetString(2)),
        ("$log", logId));

    private void InTransaction(Action work) => Guard(() =>
    {
        // Without Commit, disposing undoes everything, so a failure never leaves half a change.
        using var transaction = connection.BeginTransaction();
        work();
        transaction.Commit();
    });

    private static void Guard(Action work) => Guard(() => { work(); return true; });

    private static T Guard<T>(Func<T> work)
    {
        try { return work(); }
        catch (SqliteException e) { throw new LogStoreException("The logs could not be read or saved.", e); }
    }

    private void Execute(string sql, params (string Name, object Value)[] values)
    {
        using var command = CreateCommand(sql, values);
        command.ExecuteNonQuery();
    }

    private List<T> Read<T>(string sql, Func<SqliteDataReader, T> readRow, params (string Name, object Value)[] values)
    {
        using var command = CreateCommand(sql, values);
        using var reader = command.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read()) rows.Add(readRow(reader));
        return rows;
    }

    private SqliteCommand CreateCommand(string sql, (string Name, object Value)[] values)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in values)
            command.Parameters.AddWithValue(name, value is Guid id ? id.ToString() : value);
        return command;
    }
}
