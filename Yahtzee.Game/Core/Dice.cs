namespace Yahtzee.Core;

// this class represents the five dice that the player rolls, and which of them are being held (set aside) for the next roll.

// The five dice, and which of them the player is keeping (holding).
public class Dice
{
    public const int DiceCount = 5;

    private int[] values = new int[DiceCount];   // number on each die (1-6)
    private bool[] held = new bool[DiceCount];   // true = die is set aside
    private Random random = new Random();

    // Constructor: runs when a Dice is created.
    public Dice()
    {
        NewTurn();   // start with random faces, nothing held
    }

    // Gets the dice ready for a new turn:
    // releases all holds and gives every die a random starting face.
    public void NewTurn()
    {
        for (int i = 0; i < DiceCount; i++)
        {
            held[i] = false;
            values[i] = random.Next(1, 7);   // 1 to 6 (7 is excluded)
        }
    }

    // Returns the number on one die (1-6). The index is 0-4, where each index is one of the five dice.
    public int GetValue(int index) => values[index];

    // Returns true if one die is held.
    public bool IsHeld(int index) => held[index];

    // Returns a copy of all five values so that changing the copy does not change the real dice.
    // This done to protect dice values from being changed by accident
    public int[] GetAllValues() => (int[])values.Clone();

    // Rolls every die that is not held.
    public void RollUnheld()
    {
        for (int i = 0; i < DiceCount; i++)
        {
            if (!held[i])
            {
                values[i] = random.Next(1, 7);
            }
        }
    }

    // Holds a die if it is free, or frees it if it is held.
    public void ToggleHold(int index)
    {
        held[index] = !held[index];
    }

    // Puts the dice back exactly as they were (used when loading a saved game).
    // values and held are private fields, so the GUI cannot set them directly. This method is used to restore them from a saved game.
    public void Restore(int[] savedValues, bool[] savedHeld)
    {
        for (int i = 0; i < DiceCount; i++)
        {
            values[i] = savedValues[i];
            held[i] = savedHeld[i];
        }
    }
}