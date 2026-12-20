using Xunit;
using Yahtzee.Core;

namespace Yahtzee.Tests;

// Tests that a player's scorecard records scores and totals correctly.
public class ScoreSheetTests
{
    [Fact]
    public void EmptyScoreSheet()
    {
        ScoreSheet sheet = new ScoreSheet();
        Assert.Equal(0, sheet.GetTotal());
    }

    [Fact]
    // Records a score in a box and checks that the score is saved and the box is marked as used.
    public void Record_SavesScoreAndMarksBoxUsed()
    {
        ScoreSheet sheet = new ScoreSheet();

        sheet.Record(ScoreCategory.FullHouse, 25);

        Assert.Equal(25, sheet.GetScore(ScoreCategory.FullHouse));
        Assert.True(sheet.IsUsed(ScoreCategory.FullHouse));
    }
    [Fact]
    // Records a score of zero in a box, checks that the score is saved and the box is marked as used.
    public void Record_ZeroPoints_StillMarksBoxUsed()
    {
        ScoreSheet sheet = new ScoreSheet();

        sheet.Record(ScoreCategory.Yahtzee, 0);
        Assert.Equal(0, sheet.GetScore(ScoreCategory.Yahtzee));
        Assert.True(sheet.IsUsed(ScoreCategory.Yahtzee));
    }

    // Records scores in multiple boxes and checks that the total is calculated correctly.
    [Fact]
    public void Record_Boxes_TotalCorrect()
    {
        ScoreSheet sheet = new ScoreSheet();
        sheet.Record(ScoreCategory.Sixes, 18);
        sheet.Record(ScoreCategory.Chance, 22);

        int total = sheet.GetTotal();

        Assert.Equal(40, total);
    }

    [Fact]
    // Records a score in a box, then tries to record another score in the same box, which should throw an exception.
    public void Record_SameBoxTwice_ThrowsError()
    {
        ScoreSheet sheet = new ScoreSheet();
        sheet.Record(ScoreCategory.Chance, 20);

        Assert.Throws<InvalidOperationException>(() => sheet.Record(ScoreCategory.Chance, 15));
    }
}