using System.Text.Json;
using Yahtzee.Core;

namespace Yahtzee.Services;

// Saves a game to a JSON file and loads it back.
public static class SaveGameService
{
    // The save file goes in a "data" folder, relative to where the program is run from.
    private static readonly string SaveFolder = "data";
    public static readonly string SavePath = Path.Combine(SaveFolder, "yahtzee_save.json");

    // Checks if the save file exists.
    public static bool SaveExists() => File.Exists(SavePath);

    // Writes the game to the save file.
    public static void Save(Game game)
    {
        Directory.CreateDirectory(SaveFolder);   // create the "data" folder if it doesn't exist yet

        JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(game.ToSaveData(), options); // convert the game to a SaveData object, then to JSON
        File.WriteAllText(SavePath, json); // write the JSON to the save file
    }

    // Reads the save file and rebuilds the game. Returns null if there is no save file.
    public static Game? Load()
    {
        if (!SaveExists()) return null;

        string json = File.ReadAllText(SavePath);
        // since deserialize can return null, we add "?" to the type of data to allow null values
        SaveData? data = JsonSerializer.Deserialize<SaveData>(json);
        // if the save file is empty, data will be null, so we return null in that case
        if (data == null) return null;

        // if save file is not null then rebuild the game from the save data.
        return Game.FromSaveData(data);
    }

    // Deletes the save file (used when the saved game has been finished).
    public static void DeleteSave(){
        if (SaveExists())
        {
            File.Delete(SavePath);
        }
    }
}