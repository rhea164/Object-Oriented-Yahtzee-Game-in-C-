namespace Yahtzee.Core;

// Works out how many points a set of dice scores in a category.
public static class ScoreCalculator
{
    // Returns the points the given dice would score in the given category.
    public static int Calculate(ScoreCategory category, int[] dice)
    {
        // counts[n] = how many dice show the number n (counts[0] is not used)
        int[] counts = new int[7];
        int total = 0;

        foreach (int value in dice)
        {
            counts[value]++;
            total += value;
        }

        switch (category)
        {
            case ScoreCategory.Aces:   return counts[1] * 1;
            case ScoreCategory.Twos:   return counts[2] * 2;
            case ScoreCategory.Threes: return counts[3] * 3;
            case ScoreCategory.Fours:  return counts[4] * 4;
            case ScoreCategory.Fives:  return counts[5] * 5;
            case ScoreCategory.Sixes:  return counts[6] * 6;

            case ScoreCategory.ThreeOfAKind:  return HighestCount(counts) >= 3 ? total : 0;
            case ScoreCategory.FourOfAKind:   return HighestCount(counts) >= 4 ? total : 0;
            case ScoreCategory.FullHouse:     return HasExactly(counts, 3) && HasExactly(counts, 2) ? 25 : 0;
            case ScoreCategory.SmallStraight: return LongestRun(counts) >= 4 ? 30 : 0;
            case ScoreCategory.LargeStraight: return LongestRun(counts) >= 5 ? 40 : 0;
            case ScoreCategory.Yahtzee:       return HighestCount(counts) == 5 ? 50 : 0;
            case ScoreCategory.Chance:        return total;

            default: return 0;
        }
    }

    // The largest number of dice showing the same face.
    private static int HighestCount(int[] counts)
    {
        int highest = 0;
        for (int face = 1; face <= 6; face++)
        {
            if (counts[face] > highest)
            {
                highest = counts[face];
            }
        }
        return highest;
    }

    // True if some face appears exactly 'amount' times.
    private static bool HasExactly(int[] counts, int amount)
    {
        for (int face = 1; face <= 6; face++)
        {
            if (counts[face] == amount)
            {
                return true;
            }
        }
        return false;
    }

    // The longest run of consecutive faces, e.g. 2,3,4,5 gives 4.
    private static int LongestRun(int[] counts)
    {
        int longest = 0;
        int current = 0;
        for (int face = 1; face <= 6; face++)
        {
            if (counts[face] > 0)
            {
                current++;        // this face is present: run continues
            }
            else
            {
                current = 0;      // face missing: run is broken
            }

            if (current > longest)
            {
                longest = current; // saves the longest run seen so far
            }
        }
        return longest;
    }
}