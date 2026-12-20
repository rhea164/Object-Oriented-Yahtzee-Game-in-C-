namespace Yahtzee.Core;

// One player's scorecard: the 13 category boxes and the points for each
public class ScoreSheet
{
    public const int CategoryCount = 13;

    private int[] scores = new int[CategoryCount];   // points in each box (category) of scorecard
    private bool[] used = new bool[CategoryCount];   // true = box already filled in

    // Returns the points in a specific category.
    public int GetScore(ScoreCategory category) => scores[(int)category];

    // True if the category has already been filled in.
    public bool IsUsed(ScoreCategory category) => used[(int)category];

    // Writes points into an unused category box in scorecard.
    public void Record(ScoreCategory category, int points)
    {
        int index = (int)category;

        if (used[index])
        {
            throw new InvalidOperationException("This category has already been used.");
        }

        scores[index] = points;
        used[index] = true;
    }

    // Sum of all 13 category boxes
    public int GetTotal()
    {
        int total = 0;
        for (int i = 0; i < CategoryCount; i++)
        {
            total += scores[i];
        }
        return total;
    }

    // True when all 13 category boxes are filled in.
    public bool IsComplete()
    {
        for (int i = 0; i < CategoryCount; i++)
        {
            if (!used[i])
            {
                return false;
            }
        }
        return true;
    }
}