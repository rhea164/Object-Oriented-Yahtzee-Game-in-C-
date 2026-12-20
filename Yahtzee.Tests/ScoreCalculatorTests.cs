using Xunit;
using Yahtzee.Core;

namespace Yahtzee.Tests;

// Tests that each scoring rule gives the right number of points.
public class ScoreCalculatorTests
{
    [Fact]
    public void Threes_AddsUpOnlyTheThrees()
    {
        int[] dice = { 3, 3, 3, 1, 2 };

        int score = ScoreCalculator.Calculate(ScoreCategory.Threes, dice);

        Assert.Equal(9, score);
    }

    [Fact]
    public void FullHouse_ThreeAndTwo_Scores25()
    {
        int[] dice = { 2, 2, 5, 5, 5 };

        int score = ScoreCalculator.Calculate(ScoreCategory.FullHouse, dice);

        Assert.Equal(25, score);
    }

    [Fact]
    public void FullHouse_NotFullHouse_Scores0()
    {
        int[] dice = { 1, 2, 3, 4, 6 };

        int score = ScoreCalculator.Calculate(ScoreCategory.FullHouse, dice);

        Assert.Equal(0, score);
    }

    [Fact]
    public void SmallStraight_FourInARow_Scores30()
    {
        int[] dice = { 1, 2, 3, 4, 6 };

        int score = ScoreCalculator.Calculate(ScoreCategory.SmallStraight, dice);

        Assert.Equal(30, score);
    }

    [Fact]
    public void Yahtzee_AllFiveTheSame_Scores50()
    {
        int[] dice = { 6, 6, 6, 6, 6 };

        int score = ScoreCalculator.Calculate(ScoreCategory.Yahtzee, dice);

        Assert.Equal(50, score);
    }

    [Fact]
    public void Chance_TotalsAllDice()
    {
        int[] dice = { 1, 2, 3, 4, 4 };

        int score = ScoreCalculator.Calculate(ScoreCategory.Chance, dice);

        Assert.Equal(14, score);
    }
}