namespace Yahtzee.Core;

// The 13 scoring boxes on a Yahtzee scorecard 
public enum ScoreCategory
{
    Aces,
    Twos,
    Threes,
    Fours,
    Fives,
    Sixes,
    ThreeOfAKind,
    FourOfAKind,
    FullHouse,
    SmallStraight,
    LargeStraight,
    Yahtzee,
    Chance
}

// extensions method because enums cannot have methods
public static class ScoreCategoryExtensions
{
    /// Human-readable name shown in the GUI
    public static string DisplayName(this ScoreCategory category) => category switch
    {
        ScoreCategory.Aces => "Aces",
        ScoreCategory.Twos => "Twos",
        ScoreCategory.Threes => "Threes",
        ScoreCategory.Fours => "Fours",
        ScoreCategory.Fives => "Fives",
        ScoreCategory.Sixes => "Sixes",
        ScoreCategory.ThreeOfAKind => "Three of a Kind",
        ScoreCategory.FourOfAKind => "Four of a Kind",
        ScoreCategory.FullHouse => "Full House",
        ScoreCategory.SmallStraight => "Small Straight",
        ScoreCategory.LargeStraight => "Large Straight",
        ScoreCategory.Yahtzee => "Yahtzee",
        ScoreCategory.Chance => "Chance",
        _ => throw new ArgumentOutOfRangeException(nameof(category))
    };
}
