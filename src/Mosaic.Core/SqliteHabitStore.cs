using Microsoft.Data.Sqlite;

namespace Mosaic.Core;

/// <summary>Keeps habits in one SQLite file on the phone.</summary>
public sealed class SqliteHabitStore : IHabitStore, IDisposable
{
    private readonly SqliteConnection connection;

    public SqliteHabitStore(string path)
    {
        // Pooling would keep the file open after Dispose. One connection is enough here.
        connection = new SqliteConnection(
            new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
        connection.Open();
        CreateTables();
    }

    public void Save(Habit habit)
    {
        // An update keeps the row's position, so an edited habit stays where it was.
        using var command = CreateCommand("""
            INSERT INTO habit (id, name, days, colour, pattern)
            VALUES ($id, $name, $days, $colour, $pattern)
            ON CONFLICT (id) DO UPDATE SET
                name = excluded.name, days = excluded.days,
                colour = excluded.colour, pattern = excluded.pattern
            """);
        command.Parameters.AddWithValue("$id", habit.Id.ToString());
        command.Parameters.AddWithValue("$name", habit.Name);
        command.Parameters.AddWithValue("$days", FormatWeekdays(habit.PlannedWeekdays));
        command.Parameters.AddWithValue("$colour", habit.Tile.Colour);
        command.Parameters.AddWithValue("$pattern", habit.Tile.Pattern);
        command.ExecuteNonQuery();
    }

    public IReadOnlyList<Habit> ListHabits()
    {
        using var command = CreateCommand("SELECT id, name, days, colour, pattern FROM habit ORDER BY position");
        using var reader = command.ExecuteReader();
        var habits = new List<Habit>();
        while (reader.Read()) habits.Add(ReadHabit(reader));
        return habits;
    }

    public void Dispose() => connection.Dispose();

    private void CreateTables()
    {
        using var command = CreateCommand("""
            CREATE TABLE IF NOT EXISTS habit (
                position INTEGER PRIMARY KEY AUTOINCREMENT, -- the order habits were added
                id TEXT NOT NULL UNIQUE,
                name TEXT NOT NULL,
                days TEXT NOT NULL, -- '024' is Monday, Wednesday and Friday
                colour INTEGER NOT NULL,
                pattern INTEGER NOT NULL)
            """);
        command.ExecuteNonQuery();
    }

    private SqliteCommand CreateCommand(string sql)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        return command;
    }

    private static Habit ReadHabit(SqliteDataReader row) => new(
        Guid.Parse(row.GetString(0)),
        row.GetString(1),
        ParseWeekdays(row.GetString(2)),
        new TileStyle(row.GetInt32(3), row.GetInt32(4)));

    private static string FormatWeekdays(IReadOnlySet<int> weekdays) => string.Concat(weekdays.Order());

    private static HashSet<int> ParseWeekdays(string digits) => [.. digits.Select(digit => digit - '0')];
}
