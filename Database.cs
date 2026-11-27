using Microsoft.Data.Sqlite;

namespace ToliBichig;

public record Word(long Id, string English, string Mongolian, string Russian);

// toli.db (words) болон saved.db (saved_words) санг удирдана
public static class Database
{
    static readonly string ToliDb = "Data Source=" + Path.Combine(AppContext.BaseDirectory, "toli.db");
    static readonly string SavedDb = "Data Source=" + Path.Combine(AppContext.BaseDirectory, "saved.db");

    public static void Initialize()
    {
        Execute(ToliDb, @"CREATE TABLE IF NOT EXISTS words(
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            english TEXT NOT NULL, mongolian TEXT NOT NULL, russian TEXT NOT NULL)");

        Execute(SavedDb, @"CREATE TABLE IF NOT EXISTS saved_words(
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            english TEXT NOT NULL, mongolian TEXT NOT NULL, russian TEXT NOT NULL,
            UNIQUE(english, mongolian, russian))");

        // Сан хоосон бол эхний 10 үгийг оруулна
        if (GetWords().Count == 0)
        {
            string[,] start =
            {
                { "one", "нэг", "один" },       { "two", "хоёр", "два" },
                { "three", "гурав", "три" },    { "four", "дөрөв", "четыре" },
                { "five", "тав", "пять" },      { "six", "зургаа", "шесть" },
                { "seven", "долоо", "семь" },   { "eight", "найм", "восемь" },
                { "nine", "ес", "девять" },     { "ten", "арав", "десять" }
            };
            for (int i = 0; i < start.GetLength(0); i++)
                Add(start[i, 0], start[i, 1], start[i, 2]);
        }
    }

    public static List<Word> GetWords() =>
        Read(ToliDb, "SELECT id, english, mongolian, russian FROM words ORDER BY id");

    public static List<Word> GetSaved() =>
        Read(SavedDb, "SELECT id, english, mongolian, russian FROM saved_words ORDER BY id");

    public static void Add(string en, string mn, string ru) =>
        Execute(ToliDb, "INSERT INTO words(english, mongolian, russian) VALUES($en, $mn, $ru)",
            ("$en", en), ("$mn", mn), ("$ru", ru));

    public static void Update(long id, string en, string mn, string ru) =>
        Execute(ToliDb, "UPDATE words SET english=$en, mongolian=$mn, russian=$ru WHERE id=$id",
            ("$en", en), ("$mn", mn), ("$ru", ru), ("$id", id));

    public static void Delete(long id) =>
        Execute(ToliDb, "DELETE FROM words WHERE id=$id", ("$id", id));

    // Өмнө нь санасан үг бол false буцаана
    public static bool Save(Word w) =>
        Execute(SavedDb, "INSERT OR IGNORE INTO saved_words(english, mongolian, russian) VALUES($en, $mn, $ru)",
            ("$en", w.English), ("$mn", w.Mongolian), ("$ru", w.Russian)) > 0;

    public static void RemoveSaved(long id) =>
        Execute(SavedDb, "DELETE FROM saved_words WHERE id=$id", ("$id", id));

    static int Execute(string db, string sql, params (string Name, object Value)[] args)
    {
        using var con = new SqliteConnection(db);
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = sql;
        foreach (var a in args) cmd.Parameters.AddWithValue(a.Name, a.Value);
        return cmd.ExecuteNonQuery();
    }

    static List<Word> Read(string db, string sql)
    {
        var list = new List<Word>();
        using var con = new SqliteConnection(db);
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = sql;
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Word(r.GetInt64(0), r.GetString(1), r.GetString(2), r.GetString(3)));
        return list;
    }
}
