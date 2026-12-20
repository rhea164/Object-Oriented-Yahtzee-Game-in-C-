using Microsoft.Data.Sqlite;
using Yahtzee.Core;

namespace Yahtzee.Services;

// One high-score entry: who, how many points, and when.
// small data only class. 
public class HighScore
{
    public string PlayerName { get; set; } = "";
    public int Score { get; set; }
    public string Date { get; set; } = "";
}

// Stores completed games in an SQLite database and reads the high scores.
public static class GameDatabase
{
    private const string Folder = "data"; // the folder where the database file is stored
    private static readonly string ConnectionString = $"Data Source={Path.Combine(Folder, "yahtzee.db")}";

    // Opens the database, creating the file and the tables the first time.
    private static SqliteConnection Open()
    {
        Directory.CreateDirectory(Folder);
        SqliteConnection connection = new(ConnectionString);
        connection.Open();

        SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Games (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PlayedAt TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Results (
                GameId INTEGER NOT NULL REFERENCES Games(Id),
                PlayerName TEXT NOT NULL,
                Score INTEGER NOT NULL
            );";
        command.ExecuteNonQuery();

        return connection;
    }

    // Records a finished game: one row in Games, and one row in Results per player.
    public static void SaveCompletedGame(Game game)
    {
        using SqliteConnection connection = Open(); // open the database and close it when done. "using" means close the connection automatically when this method ends

        // 1. Add the game with the current date and time, and get its new Id.
        SqliteCommand addGame = connection.CreateCommand();
        addGame.CommandText = "INSERT INTO Games (PlayedAt) VALUES ($date); SELECT last_insert_rowid();";
        addGame.Parameters.AddWithValue("$date", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        long gameId = Convert.ToInt64(addGame.ExecuteScalar()); // ExecuteScalar() returns the first column of the first row of the result, which is the new Id of the game we just added.

        // 2. Add each player's result, linked to that game.
        for (int p = 0; p < game.PlayerCount; p++)
        {
            Player player = game.GetPlayer(p);

            SqliteCommand addResult = connection.CreateCommand();
            addResult.CommandText = "INSERT INTO Results (GameId, PlayerName, Score) VALUES ($gameId, $name, $score);";
            addResult.Parameters.AddWithValue("$gameId", gameId);
            addResult.Parameters.AddWithValue("$name", player.Name);
            addResult.Parameters.AddWithValue("$score", player.Sheet.GetTotal());
            addResult.ExecuteNonQuery(); // ExecuteNonQuery() runs the command but doesn't return any results (for insert,create)
        }
    }

    // The five highest scores of all time.
    public static List<HighScore> GetTopScores()
    {
        using SqliteConnection connection = Open();

        SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Results.PlayerName, Results.Score, Games.PlayedAt
            FROM Results JOIN Games ON Results.GameId = Games.Id
            ORDER BY Results.Score DESC
            LIMIT 5;";

        return ReadHighScores(command);
    }

    // The five highest scores of one player (name matched ignoring capital letters).
    public static List<HighScore> GetTopScoresForPlayer(string playerName)
    {
        using SqliteConnection connection = Open();

        SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Results.PlayerName, Results.Score, Games.PlayedAt
            FROM Results JOIN Games ON Results.GameId = Games.Id
            WHERE Results.PlayerName = $name COLLATE NOCASE
            ORDER BY Results.Score DESC
            LIMIT 5;";
        command.Parameters.AddWithValue("$name", playerName);

        return ReadHighScores(command);
    }

    // Runs a SELECT command and turns each result row into a HighScore.
    private static List<HighScore> ReadHighScores(SqliteCommand command)
    {
        List<HighScore> scores = [];

        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            scores.Add(new HighScore
            {
                PlayerName = reader.GetString(0),
                Score = reader.GetInt32(1),
                Date = reader.GetString(2)
            });
        }

        return scores;
    }
}