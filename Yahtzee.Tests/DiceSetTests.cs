using Xunit;
using Yahtzee.Core;

namespace Yahtzee.Tests;

// Tests that the dice start correctly and can be held and released.
public class DiceTests
{
    [Fact]
    public void NewDice_EveryDieShowsAFaceFrom1To6()
    {
        Dice dice = new Dice();

        // Check that each die's value is between 1 and 6
        for (int i = 0; i < Dice.DiceCount; i++)
        {
            Assert.InRange(dice.GetValue(i), 1, 6);
        }
    }

    [Fact]
    public void NewDice_NoDiceAreHeld()
    {
        Dice dice = new Dice();

        for (int i = 0; i < Dice.DiceCount; i++)
        {
            Assert.False(dice.IsHeld(i));
        }
    }

    [Fact]
    public void ToggleHold_OnceHolds_TwiceReleases()
    {
        Dice dice = new Dice();

        dice.ToggleHold(2); // hold the 3rd die
        Assert.True(dice.IsHeld(2)); 

        dice.ToggleHold(2); // release 3rd die
        Assert.False(dice.IsHeld(2));
    }

    [Fact]
    public void NewTurn_ReleasesAllHeldDice()
    {
        Dice dice = new Dice();
        dice.ToggleHold(0);
        dice.ToggleHold(4);

        dice.NewTurn(); // moves to new turn i.e. passes to next player or round

        Assert.False(dice.IsHeld(0));
        Assert.False(dice.IsHeld(4));
    }

    [Fact]
    // Checks that GetAllValues returns a copy of the dice values, so that changing the copy does not change the real dice.
    public void GetAllValues_ReturnsACopy()
    {
        Dice dice = new Dice();
        int realValue = dice.GetValue(0);

        int[] copy = dice.GetAllValues();
        copy[0] = 0;   // try to change the copy

        Assert.Equal(realValue, dice.GetValue(0));   // the real die is unchanged
    }
}