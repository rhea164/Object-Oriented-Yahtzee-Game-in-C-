namespace Yahtzee.Core;

// The referee: keeps track of whose turn it is, the round and rolls left,
// and makes sure every move follows the rules.
public class Game
{
    public const int MaxRolls = 3;
    public const int TotalRounds = 13;

    private List<Player> players;
    private int currentIndex = 0;   // position of the current player in the list

    public Dice Dice { get; } = new Dice();
    public int Round { get; private set; } = 1; 
    public int RollsLeft { get; private set; } = MaxRolls; //how many rolls of the current turn are left 
    public bool IsOver { get; private set; } = false; //is the game (all 13 rounds) over yet

    // Constructor: takes the players in turn order.
    public Game(List<Player> players)
    {
        if (players.Count == 0)
        {
            throw new ArgumentException("A game needs at least one player.");
        }
        this.players = players;   
    }

    // ** Reading the game state (used by the GUI) **

    public Player CurrentPlayer => players[currentIndex];
    public int PlayerCount => players.Count;
    public Player GetPlayer(int index) => players[index];

    //game rules for when roll, hold and score can occur
    public bool HasRolled => RollsLeft < MaxRolls;                 // rolled at least once this turn?
    public bool CanRoll => !IsOver && RollsLeft > 0;
    public bool CanHold => !IsOver && HasRolled && RollsLeft > 0;  // only between rolls 
    public bool CanScore => !IsOver && HasRolled;                  // must roll before scoring

    // ** Moves **

    // Rolls all dice that are not held.
    public void Roll()
    {
        if (!CanRoll)
        {
            throw new InvalidOperationException("No rolls left this turn.");
        }
        Dice.RollUnheld();
        RollsLeft--;
    }

    // Holds or releases one die.
    public void ToggleHold(int index)
    {
        if (!CanHold)
        {
            throw new InvalidOperationException("Dice can only be held between rolls.");
        }
        Dice.ToggleHold(index);
    }

    // What the current dice WOULD score in a category (for the score preview).
    public int PreviewScore(ScoreCategory category)
    {
        return ScoreCalculator.Calculate(category, Dice.GetAllValues());
    }

    // Scores the current dice in a category, then moves on to the next turn.
    public void Score(ScoreCategory category)
    {
        if (!CanScore)
        {
            throw new InvalidOperationException("You must roll before scoring.");
        }
        if (CurrentPlayer.Sheet.IsUsed(category))
        {
            throw new InvalidOperationException("This category has already been used.");
        }

        int points = ScoreCalculator.Calculate(category, Dice.GetAllValues());
        CurrentPlayer.Sheet.Record(category, points);
        NextTurn();
    }

    // Players sorted by total score, highest first.
    public List<Player> GetRankings()
    {
        return players.OrderByDescending(p => p.Sheet.GetTotal()).ToList();
    }

    // ** Private helpers **

    // Passes the turn to the next player, and starts a new round when everyone has played.
    private void NextTurn()
    {
        Dice.NewTurn();
        RollsLeft = MaxRolls;
        currentIndex++;

        if (currentIndex == players.Count)   // everyone has had their turn this round
        {
            currentIndex = 0;
            if (Round == TotalRounds)
            {
                // at end of game (all 13 rounds), RollsLeft is 3 and CurrentPlayer 
                // is Player 1, but the game is over so no more rolls (hasRolled is false) or scoring can occur
                IsOver = true; 
            }
            else
            {
                Round++;
            }
        }
    }
    // ** saving and loading **

    // Copies the current game into a SaveData object (used when saving).
    public SaveData ToSaveData()
    {
        SaveData data = new()
        {
            CurrentIndex = currentIndex,
            Round = Round,
            RollsLeft = RollsLeft
        };

        for (int i = 0; i < Dice.DiceCount; i++)
        {
            data.DiceValues[i] = Dice.GetValue(i);
            data.DiceHeld[i] = Dice.IsHeld(i);
        }

        // saving each player's name, isComputer, scores and used for each category into the SaveData object
        foreach (Player player in players)
        {
            PlayerData playerData = new() { Name = player.Name, IsComputer = player.IsComputer };
            for (int c = 0; c < ScoreSheet.CategoryCount; c++)
            {
                playerData.Scores[c] = player.Sheet.GetScore((ScoreCategory)c);
                playerData.Used[c] = player.Sheet.IsUsed((ScoreCategory)c);
            }
            data.Players.Add(playerData);
        }

        return data;
    }

    // Creates a game from saved data (used when loading).
    public static Game FromSaveData(SaveData data)
    {
        List<Player> loadedPlayers = [];
        // playerData has name, isComputer, scores and used for each category.
        foreach (PlayerData playerData in data.Players)
        {
            Player player = new (playerData.Name, playerData.IsComputer);
            // creating a new player and restoring their scorecard from the saved data
            for (int c = 0; c < ScoreSheet.CategoryCount; c++)
            {
                if (playerData.Used[c])
                {
                    player.Sheet.Record((ScoreCategory)c, playerData.Scores[c]);
                }
            }
            // adding the restored player to the list of players for the game
            loadedPlayers.Add(player);
        }

        Game game = new(loadedPlayers);
        game.currentIndex = data.CurrentIndex;
        game.Round = data.Round;
        game.RollsLeft = data.RollsLeft;
        game.Dice.Restore(data.DiceValues, data.DiceHeld);
        return game;
}

}