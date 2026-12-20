using Xunit;
using Yahtzee.Core;

namespace Yahtzee.Tests;

// Tests that the AI makes sensible, legal decisions.
public class AIOpponentTests
{
    private static Game CreateGame()
    {
        return new Game(new List<Player> { new Player("Computer", true) });
    }

    [Fact]
    public void FindBestCategory_Test()
    {
        Game game = CreateGame();
        game.Roll();
        // Restore(values,held) used to set values, so that we can see if the best category is chosen,
        // given a particular combination of dice.
        game.Dice.Restore(new int[] { 6, 6, 6, 6, 6 }, new bool[5]);   // set the dice ourselves

        ScoreCategory choice = AIOpponent.FindBestCategory(game);

        Assert.Equal(ScoreCategory.Yahtzee, choice);
    }

    [Fact]
    public void FindBestCategory_NotChooseUsedCategory()
    {
        Game game = CreateGame();
        game.CurrentPlayer.Sheet.Record(ScoreCategory.Yahtzee, 50);   // Yahtzee already used
        game.Roll();
        game.Dice.Restore([6, 6, 6, 6, 6], new bool[5]);

        ScoreCategory choice = AIOpponent.FindBestCategory(game);

        Assert.NotEqual(ScoreCategory.Yahtzee, choice);
    }

    [Fact]
    public void HoldMostCommonFace_Test()
    {
        Game game = CreateGame();
        game.Roll();
        game.Dice.Restore([4, 2, 4, 6, 4], new bool[5]);   // three 4s

        AIOpponent.HoldMostCommonFace(game);

        // The AI should hold the three 4s, and not hold the 2 or 6.
        Assert.True(game.Dice.IsHeld(0));    // 4
        Assert.False(game.Dice.IsHeld(1));   // 2
        Assert.True(game.Dice.IsHeld(2));    // 4
        Assert.False(game.Dice.IsHeld(3));   // 6
        Assert.True(game.Dice.IsHeld(4));    // 4
    }

  
}