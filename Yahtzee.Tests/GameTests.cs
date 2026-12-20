using Xunit;
using Yahtzee.Core;

namespace Yahtzee.Tests;

// Tests that the Game class follows the turn rules correctly.
public class GameTests
{
    // Helper: creates a new game with two human players.
    private static Game CreateGame()
    {
        List<Player> players = new List<Player>
        {
            new Player("Rhea", false),
            new Player("Tom", false)
        };
        return new Game(players);
    }

    [Fact]
    public void NewGame_StartsRoundOneThreeRolls()
    {
        Game game = CreateGame();

        Assert.Equal(1, game.Round);
        Assert.Equal(3, game.RollsLeft);
        Assert.Equal("Rhea", game.CurrentPlayer.Name);
    }

    [Fact]
    public void Roll_UsesUpOneRoll()
    {
        Game game = CreateGame();

        game.Roll();

        Assert.Equal(2, game.RollsLeft);
    }

    [Fact]
    public void BeforeRolling_CannotScore()
    {
        Game game = CreateGame();

        Assert.False(game.CanScore);
        Assert.Throws<InvalidOperationException>(() => game.Score(ScoreCategory.Chance));
    }

    [Fact]
    public void AfterThreeRolls_CannotRollAgain()
    {
        Game game = CreateGame();
        game.Roll();
        game.Roll();
        game.Roll();

        Assert.False(game.CanRoll);
        Assert.Throws<InvalidOperationException>(() => game.Roll());
    }

    [Fact]
    public void HeldDie_KeepsItsValueWhenRolling()
    {
        Game game = CreateGame();
        game.Roll();
        game.ToggleHold(0);
        // Save the value of the held die before rolling again
        int heldValue = game.Dice.GetValue(0);

        game.Roll();
        // Check that the held die's value is unchanged
        Assert.Equal(heldValue, game.Dice.GetValue(0));
    }

    [Fact]
    public void Score_PassesTurnToNextPlayer()
    {
        Game game = CreateGame();
        game.Roll();

        game.Score(ScoreCategory.Chance);

        Assert.Equal("Tom", game.CurrentPlayer.Name);
        Assert.Equal(3, game.RollsLeft);
    }

    [Fact]
    public void AfterBothPlayersScore_BeginNextRound()
    {
        Game game = CreateGame();
        Assert.Equal(1, game.Round); // Check that the game starts at round 1
        game.Roll();
        game.Score(ScoreCategory.Chance);   // Rhea (1st player)
        game.Roll();
        game.Score(ScoreCategory.Chance);   // Tom (2nd player)

        Assert.Equal(2, game.Round);
        Assert.Equal("Rhea", game.CurrentPlayer.Name);
    }

    [Fact]
    public void FullGame_EndsAfter13Rounds()
    {
        Game game = CreateGame();

        // Each round, both players roll once and use a different category.
        for (int round = 0; round < 13; round++)
        {
            game.Roll();
            game.Score((ScoreCategory)round);   // Rhea
            game.Roll();
            game.Score((ScoreCategory)round);   // Sam
        }

        Assert.True(game.IsOver);
    }
}