using Xunit;
using Yahtzee.Core;
using Yahtzee.Services;

namespace Yahtzee.Tests;

// Tests that a saved game comes back exactly as it was.
public class SaveLoadTests
{
    // Helper: a game in progress: Rhea has scored, and it's Sam's turn with one die held.
    private static Game CreateGameInProgress()
    {
        Game game = new Game(new List<Player> { new Player("Rhea", false), new Player("Sam", false) });
        game.Roll();
        game.Score(ScoreCategory.Chance);   // Rhea scores
        game.Roll();                        // Sam rolls
        game.ToggleHold(0);                 // and holds die 0
        return game;
    }

    [Fact]
    // checks if conversion from game to SaveData object and vice versa is intact
    public void ConvertGame_KeepsState()
    {
        Game original = CreateGameInProgress();

        // Save the game to a data object, then load it from that data object.
        Game copy = Game.FromSaveData(original.ToSaveData());

        Assert.Equal(original.Round, copy.Round);
        Assert.Equal(original.RollsLeft, copy.RollsLeft);
        Assert.Equal("Sam", copy.CurrentPlayer.Name);
        Assert.Equal(original.GetPlayer(0).Sheet.GetScore(ScoreCategory.Chance),
                     copy.GetPlayer(0).Sheet.GetScore(ScoreCategory.Chance));
        for (int i = 0; i < Dice.DiceCount; i++)
        {
            Assert.Equal(original.Dice.GetValue(i), copy.Dice.GetValue(i));
            Assert.Equal(original.Dice.IsHeld(i), copy.Dice.IsHeld(i));
        }
    }

    [Fact]
    // checks if saving to a file and loading from that file is intact
    public void SaveAndLoadFile_KeepsState()
    {
        Game original = CreateGameInProgress();

        SaveGameService.Save(original);
        Game? loaded = SaveGameService.Load();

        Assert.NotNull(loaded);
        Assert.Equal(original.Round, loaded.Round);
        Assert.Equal("Sam", loaded.CurrentPlayer.Name);
        SaveGameService.DeleteSave();   // delete the test file
    }

    [Fact]
    // checks if deleting a save file works
    public void DeleteSave_RemovesSaveFile()
    {
        SaveGameService.Save(CreateGameInProgress());

        SaveGameService.DeleteSave();

        Assert.False(SaveGameService.SaveExists()); // check that the file is gone
        Assert.Null(SaveGameService.Load()); // check that loading returns null 
    }
}