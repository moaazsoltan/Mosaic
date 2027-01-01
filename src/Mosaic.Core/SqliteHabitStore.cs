using Microsoft.Data.Sqlite;

namespace Mosaic.Core;

/// <summary>Keeps habits and their tiles in one SQLite file on the phone.</summary>
public sealed class SqliteHabitStore : IHabitStore, IDisposable
{
    private readonly SqliteConnection connection;

    public SqliteHabitStore(string path)
    {
        var options = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Pooling = false, // pooling would keep the file open after Dispose
            ForeignKeys = true, // makes the database enforce the REFERENCES rule below
        };
        connection = new SqliteConnection(options.ToString());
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

    public void Delete(Guid habitId)
    {
        using var command = CreateCommand("DELETE FROM habit WHERE id = $habit");
        command.Parameters.AddWithValue("$habit", habitId.ToString());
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

    public void LayTile(Guid habitId, DateOnly day) =>
        ChangeTile("INSERT INTO tick (habit_id, day) VALUES ($habit, $day) ON CONFLICT DO NOTHING", habitId, day);

    public void RemoveTile(Guid habitId, DateOnly day) =>
        ChangeTile("DELETE FROM tick WHERE habit_id = $habit AND day = $day", habitId, day);

    public IReadOnlySet<DateOnly> GetDoneDays(Guid habitId)
    {
        using var command = CreateCommand("SELECT day FROM tick WHERE habit_id = $habit");
        command.Parameters.AddWithValue("$habit", habitId.ToString());
        using var reader = command.ExecuteReader();
        var days = new HashSet<DateOnly>();
        while (reader.Read()) days.Add(DayText.Parse(reader.GetString(0)));
        return days;
    }

    public void Dispose() => connection.Dispose();

    private void ChangeTile(string sql, Guid habitId, DateOnly day)
    {
        using var command = CreateCommand(sql);
        command.Parameters.AddWithValue("$habit", habitId.ToString());
        command.Parameters.AddWithValue("$day", DayText.Format(day));
        command.ExecuteNonQuery();
    }

    private void CreateTables()
    {
        using var command = CreateCommand("""
            CREATE TABLE IF NOT EXISTS habit (
                position INTEGER PRIMARY KEY AUTOINCREMENT, -- the order habits were added
                id TEXT NOT NULL UNIQUE,
                name TEXT NOT NULL,
                days TEXT NOT NULL, -- '024' is Monday, Wednesday and Friday
                colour INTEGER NOT NULL,
                pattern INTEGER NOT NULL);
            CREATE TABLE IF NOT EXISTS tick (
                habit_id TEXT NOT NULL REFERENCES habit (id) ON DELETE CASCADE, -- history goes with its habit
                day TEXT NOT NULL, -- YYYY-MM-DD
                PRIMARY KEY (habit_id, day)) -- one per habit per day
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
