using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace Yahtzee.UI;

// Draws one die: a white rounded square with 1-6 black dots (pips).
public class DieView : Border
{
    // The face is a 3x3 grid of 9 spots:
    //   0 1 2
    //   3 4 5
    //   6 7 8
    // PipSpots[value] lists which spots have a dot for that face value.
    private static readonly int[][] PipSpots =
    [
        [],                  // 0 (not used)
        [4],                 // 1
        [0, 8],              // 2
        [0, 4, 8],           // 3
        [0, 2, 6, 8],        // 4
        [0, 2, 4, 6, 8],     // 5
        [0, 2, 3, 5, 6, 8],  // 6
    ];

    // An array of 9 ellipses, one for each pip spot.
    private readonly Ellipse[] pips = new Ellipse[9];

    public DieView()
    {
        // How the die itself looks
        Width = 80;
        Height = 80;
        CornerRadius = new CornerRadius(12);
        Background = Brushes.White;
        BorderBrush = Brushes.DimGray;
        BorderThickness = new Thickness(2);
        Padding = new Thickness(8);

        // A 3x3 grid holding 9 dots; the grid fills its cells in order 0-8
        UniformGrid grid = new() { Rows = 3, Columns = 3 };
        for (int i = 0; i < 9; i++)
        {
            pips[i] = new Ellipse
            {
                Width = 14,
                Height = 14,
                Fill = Brushes.Transparent,   // hidden, but still takes its cell
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            grid.Children.Add(pips[i]);
        }
        Child = grid;   // put the grid inside the die
    }

    // Shows a face (1-6): each dot is black if that face uses it, otherwise transparent.
    public void ShowValue(int value)
    {
        for (int i = 0; i < 9; i++)
        {
            //is spot i in this face's list?
            bool hasDot = PipSpots[value].Contains(i);
            pips[i].Fill = hasDot ? Brushes.Black : Brushes.Transparent;
        }
    }

    public void ShowHeld(bool isHeld)
    {
        Background = isHeld ? Brushes.Moccasin : Brushes.White;
        BorderBrush = isHeld ? Brushes.DarkOrange : Brushes.DimGray;
        BorderThickness = new Thickness(isHeld ? 4 : 2);
    }
}