namespace Yahtzee.Core;

// A simple computer strategy: keep the most common number, roll the rest,
// then score in whichever unused category gives the most points.
public static class AIOpponent 
{
    // Plays one whole turn for the current player. Returns the category it scored in.
    public static ScoreCategory PlayTurn(Game game)
    {
        game.Roll();                  // first roll

        // while the computer still has rolls left, hold the most common face and roll the rest
        while (game.CanRoll)          // second and third rolls
        {
            HoldMostCommonFace(game); 
            game.Roll();
        }

        // find the best category to score in and score it
        ScoreCategory best = FindBestCategory(game);
        game.Score(best);
        return best;
    }

    // Holds every die showing the most common number, and releases the rest.
    public static void HoldMostCommonFace(Game game)
    {
        // Count how many dice show each face
        int[] counts = new int[7];
        
        //loops through every die and counts how many of each face is present in the current roll
        for (int i = 0; i < Dice.DiceCount; i++)
        {
            // counts[0] is not used, counts[1] = how many dice show 1, counts[2] = how many dice show 2, etc.
            counts[game.Dice.GetValue(i)]++;
        }

        // Find the face that appears most often (on a tie, the higher face).
        int bestFace = 1;
        for (int face = 2; face <= 6; face++)
        {
            // if the current face has more or equal counts than the best face, update bestFace to the current face
            // eg. if counts[3] = 2 and counts[5] = 2, bestFace will be updated to 5 since it is higher than 3
            if (counts[face] >= counts[bestFace])
            {
                bestFace = face;
            }
        }

        // Hold the dice showing that face; release all others.
        // go through every die
        for (int i = 0; i < Dice.DiceCount; i++)
        {
            // if the die is showing the best face, it should be held, otherwise it should be released
            bool shouldHold = game.Dice.GetValue(i) == bestFace;
            // if the die is not in the desired state (held or released), toggle its state
            //eg. if the die is held but should be released, toggle it to release it
            if (game.Dice.IsHeld(i) != shouldHold)
            {
                game.ToggleHold(i);
            }
        }
    }

    // Finds the unused category that scores the most with the current dice.
    public static ScoreCategory FindBestCategory(Game game)
    {
        ScoreCategory best = ScoreCategory.Chance;
        int bestPoints = -1; // start with a score lower than any possible score (0 is the lowest possible score)
                            // so that even if every category scores 0, the first unused category will be chosen as the best

        // iterate through all categories and find the one that gives the most points with the current dice
        for (int c = 0; c < ScoreSheet.CategoryCount; c++)
        {
            ScoreCategory category = (ScoreCategory)c;

            if (game.CurrentPlayer.Sheet.IsUsed(category))
            {
                continue;   // skip used categories and go to the next loop pass (next category)
            }

            int points = game.PreviewScore(category);
            if (points > bestPoints)
            {
                best = category;
                bestPoints = points;
            }
        }

        return best;
    }
}