namespace Yahtzee.Core;

// A person (or computer) playing the game, with their own scorecard.
public class Player
{
    public string Name { get; }
    public bool IsComputer { get; }
    public ScoreSheet Sheet { get; } = new ScoreSheet();

    // Constructor: runs when a Player is created.
    public Player(string name, bool isComputer)
    {
        Name = name;
        IsComputer = isComputer;
    }
}