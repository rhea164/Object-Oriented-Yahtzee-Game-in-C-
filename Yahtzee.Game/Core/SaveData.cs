namespace Yahtzee.Core;

// Everything needed to resume a game. This is what gets written to the save file.
// separate class for the data to be saved as the game logic has this data in private fields.
public class SaveData
{
    public List<PlayerData> Players { get; set; } = []; // the players in turn order
    public int CurrentIndex { get; set; } // position of the current player in the list
    public int Round { get; set; } // which round of the game (1-13) is being played    
    public int RollsLeft { get; set; } // how many rolls of the current turn are left (0-3)
    public int[] DiceValues { get; set; } = new int[Dice.DiceCount]; // the numbers showing on the five dice (1-6)
    public bool[] DiceHeld { get; set; } = new bool[Dice.DiceCount]; // array of dies that are held (true = held, false = free)
}

// One player's saved information.
public class PlayerData
{
    public string Name { get; set; } = "";
    public bool IsComputer { get; set; } // true if this is a computer player
    public int[] Scores { get; set; } = new int[ScoreSheet.CategoryCount];
    public bool[] Used { get; set; } = new bool[ScoreSheet.CategoryCount]; // true = category has been filled in
}