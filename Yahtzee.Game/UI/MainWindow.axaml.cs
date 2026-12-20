using Avalonia.Controls;
using Yahtzee.Core;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia;
using Avalonia.Media;
using Yahtzee.Services;

namespace Yahtzee.UI;

// The main window of the program, which shows the start screen, the game screen, the results screen, and the high scores screen.

public partial class MainWindow : Window
{
    private Game? game; //null until the player clicks Start, then a new Game is created and stored here.
    private DieView[] dieViews = new DieView[Dice.DiceCount];
    private Button[] categoryButtons = new Button[ScoreSheet.CategoryCount];

    // These arrays hold the controls for the player name boxes and AI checkboxes on the start screen.
    private StackPanel[] playerRows;
    private TextBox[] nameBoxes;
    private CheckBox[] aiBoxes;
    private bool hasUnsavedChanges = false;   // true when something happened since the last save
    private bool isSavedGame = false;   // true if the current game is the one in the save file
    private bool isComputerPlaying = false;   // true while an AI opponent is taking its turn
    private const int AiPauseMs = 800;        // pause between AI opponent moves (milliseconds)

    public MainWindow()
    {
        InitializeComponent();

        // The four player rows, name boxes, and AI checkboxes are in arrays so we can loop through them.
        playerRows = [PlayerRow1, PlayerRow2, PlayerRow3, PlayerRow4];
        nameBoxes = [NameBox1, NameBox2, NameBox3, NameBox4];
        aiBoxes = [AiBox1, AiBox2, AiBox3, AiBox4];

        // Connecting the menu items and buttons to their event handlers 
        ExitMenuItem.Click += (_, _) => Close();
        NewGameMenuItem.Click += (_, _) => ShowStartScreen();
        StartButton.Click += OnStartClicked;
        RollButton.Click += OnRollClicked;
        PlayAgainButton.Click += (_, _) => ShowStartScreen();
        PlayerCountBox.SelectionChanged += (_, _) => ShowPlayerRows();

        //load and save buttons 
        SaveMenuItem.Click += (_, _) => SaveGame();
        LoadMenuItem.Click += (_, _) => LoadGame();
        SaveAndExitButton.Click += OnSaveAndExitClicked;
        ExitWithoutSavingButton.Click += OnExitWithoutSavingClicked;
        CancelExitButton.Click += (_, _) => ExitPanel.IsVisible = false;
        Closing += OnWindowClosing;

        // high scores buttons 
        HighScoresMenuItem.Click += (_, _) => ShowHighScores();
        SearchButton.Click += (_, _) => ShowPlayerScores();
        BackButton.Click += (_, _) => CloseHighScores();

        // Create the five dice and put them in the dice row.
        for (int i = 0; i < Dice.DiceCount; i++)
        {
            int index = i;
            dieViews[i] = new DieView();
            dieViews[i].PointerPressed += (_, _) => OnDieClicked(index);
            // LinePanel.Children.Add(dieViews[i]);
        }
        dieViews[2].ShowHeld(true);

        // Create one row per category: name on the left, score button on the right.
        for (int c = 0; c < ScoreSheet.CategoryCount; c++)
        {
            ScoreCategory category = (ScoreCategory)c;

            // Add a new row to the grid, as tall as its contents
            ScoreGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Column 0: the category name
            TextBlock nameText = new TextBlock
            {
                Text = category.DisplayName(),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(nameText, c);
            Grid.SetColumn(nameText, 0);
            ScoreGrid.Children.Add(nameText);

            // Column 1: the score button
            categoryButtons[c] = new Button
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2)
            };
            categoryButtons[c].Click += (_, _) => OnCategoryClicked(category);
            Grid.SetRow(categoryButtons[c], c);
            Grid.SetColumn(categoryButtons[c], 1);
            ScoreGrid.Children.Add(categoryButtons[c]);
        }

        RefreshScreen();
    }

    // Shows one screen and hides all the others. Also clears the status message.
    //all screens are different control types
    private void ShowScreen(Control screen)
    {
        StatusText.Text = "";
        StartPanel.IsVisible = screen == StartPanel;
        GamePanel.IsVisible = screen == GamePanel;
        ResultsPanel.IsVisible = screen == ResultsPanel;
        HighScoresPanel.IsVisible = screen == HighScoresPanel;
    }

    //shows the start screen and hides the game.
    private void ShowStartScreen()
    {
        StartErrorText.Text = "";
        ShowScreen(StartPanel);
      
    }

    private void ShowHighScores()
    {
        TopScoresText.Text = FormatScores(GameDatabase.GetTopScores());
        PlayerScoresText.Text = "";
        ShowScreen(HighScoresPanel);

    }

    // Shows the top scores for the player whose name is in the search box.
    private void ShowPlayerScores()
    {
        string name = (SearchNameBox.Text ?? "").Trim();
        if (name == "")
        {
            PlayerScoresText.Text = "Please enter a name.";
            return;
        }
        else
        {
            PlayerScoresText.Text = FormatScores(GameDatabase.GetTopScoresForPlayer(name));
        }
    }

    //close the high scores screen. back to game if one is in progress, else the start screen.
    private void CloseHighScores()
    {
        if (game != null && !game.IsOver)
        {
            ShowScreen(GamePanel);
        }
        else
        {
            ShowScreen(StartPanel);
        }
    }

    // Turns a list of high scores into lines of text, e.g. "1. Rhea: 245   (2026-10-10 14:30)".
    private static string FormatScores(List<HighScore> scores)
    {
        if (scores.Count == 0)
        {
            return "No games found.";
        }

        string text = "";
        for (int i = 0; i < scores.Count; i++)
        {
            text += $"{i + 1}. {scores[i].PlayerName} : {scores[i].Score} points ({scores[i].Date})\n";
        }
        return text;

    }

    // Runs when the Start button is clicked: creates a new game with player name and shows the game screen.
    private async void OnStartClicked(object? sender, RoutedEventArgs e)
    {
        int count = PlayerCountBox.SelectedIndex + 1;
        List<Player> players = new List<Player>();

        for (int i = 0; i < count; i++)
        {
            string name = (nameBoxes[i].Text ?? "").Trim();
            if (name == "")
            {
                StartErrorText.Text = $"Please enter a name for player {i + 1}.";
                return;
            }

            bool isComputer = aiBoxes[i].IsChecked == true;
            players.Add(new Player(name, isComputer));
        }

        game = new Game(players);
        isSavedGame = false;   // a brand-new game isn't in the save file   
        hasUnsavedChanges = true;  // a new game hasn't been saved yet
        ShowScreen(GamePanel);
        await PlayComputerTurns();   // in case player 1 is a computer
        // mark that the game has unsaved changes since it is a new game


    }

    // Runs when the Roll button is clicked.
    private void OnRollClicked(object? sender, RoutedEventArgs e)
    {
        game.Roll();
        RefreshScreen();

        // mark that the game has unsaved changes since the player rolled the dice
        hasUnsavedChanges = true;
    }

    // Runs when a die is clicked: toggles whether it is held or not.
    private void OnDieClicked(int index)
    {
        if (game == null || !game.CanHold || isComputerPlaying) return;

        game.ToggleHold(index);
        RefreshScreen();

        // mark that the game has unsaved changes since the player changed which dice are held
        hasUnsavedChanges = true;
    }
    //runs when a category is clicked: scores it, which ends the turn.
    private async void OnCategoryClicked(ScoreCategory c)
    {
        // if the game is over, or the player hasn't rolled yet, or this category is already used, do nothing
        if (game == null || !game.CanScore || game.CurrentPlayer.Sheet.IsUsed(c))
        {
            return;
        }
        game.Score(c);
        // human changed the game: mark that the game has unsaved changes since the player scored a category 
        hasUnsavedChanges = true;
        await PlayComputerTurns();
    }

    // ** Methods for AI Component **
    // Lets computer players take their turns one step at a time, so the player can watch.
    // Stops when it's a human's turn or the game ends.
    // async because it uses await to pause between each computer move so the player can see what the computer did.
    private async Task PlayComputerTurns()
    {
        if (game == null) return;

        isComputerPlaying = true;
        string lastMessage = "";
        while (!game.IsOver && game.CurrentPlayer.IsComputer)
        {
            Player computer = game.CurrentPlayer;

            // Roll up to three times, holding the most common number between rolls.
            // pauses after each roll and hold.
            while (game.CanRoll)
            {
                if (game.HasRolled)
                {
                    AIOpponent.HoldMostCommonFace(game);
                    await ShowAndPause();
                }
                game.Roll();
                await ShowAndPause();
            }

            //score in the best category and show what it chose
            ScoreCategory category = AIOpponent.FindBestCategory(game);
            game.Score(category);
            lastMessage = $"{computer.Name} scored {computer.Sheet.GetScore(category)} in {category.DisplayName()}.\n";
            RefreshScreen();
            StatusText.Text = lastMessage;
            await Task.Delay(AiPauseMs * 2);   // a longer pause so the message can be read
            hasUnsavedChanges = true;   // the computer changed the game
        }

        isComputerPlaying = false;
        //RefreshScreen() called again because isComputerPlaying is set to false so the buttons need to be re enabled. 
        RefreshScreen();
        // message is set again because RefreshScreen() clears it and the message would vanish otherwise, leading to the human player being unable to read it.
        StatusText.Text = lastMessage;

        if (game.IsOver)
        {
            GameDatabase.SaveCompletedGame(game);
            // if the game that just got over was the one in the save file, delete the save file since the game is finished.
            if (isSavedGame) 
            {
                SaveGameService.DeleteSave();  
            }
            ShowResults();
        }
    }

    // Redraws the screen, then waits a moment so the player can see the computer's move.
    private async Task ShowAndPause()
    {
        RefreshScreen();
        await Task.Delay(AiPauseMs);
    }

    private void ShowResults()
    {
        StatusText.Text = "";
        List<Player> ranking = game.GetRankings();
        int topScore = ranking[0].Sheet.GetTotal();
        // if only one player then show the final score.
        if (ranking.Count == 1)
        {
            WinnerText.Text = $"Final score: {topScore}";
        }
        // if the top two players have the same score then show that it is a tie.
        else if (ranking[1].Sheet.GetTotal() == topScore)
        {
            WinnerText.Text = $"It's a tie at {topScore} points!";
        }
        else
        {
            // if the top player has a higher score than the second player then show that they won.
            WinnerText.Text = $"{ranking[0].Name} wins with {topScore} points!";
        }

        // clear the old table
        ResultsGrid.Children.Clear();
        ResultsGrid.RowDefinitions.Clear();

        // Add the header row
        AddResultsRow("Rank", "Player", "Score", true);

        // Add one row per player, with ties sharing the same rank number.
        int rank = 1;
        // store the score of the top score player so that we can compare it to the next player.
        int previousScore = ranking[0].Sheet.GetTotal();

        for (int p = 0; p < ranking.Count; p++)
        {
            int total = ranking[p].Sheet.GetTotal();

            // if the current player's score is different from the previous player's score, update the rank.
            if (total != previousScore)   // lower than the player above: next rank
            {
                rank++;
                previousScore = total;
            }

            AddResultsRow(rank.ToString(), ranking[p].Name, total.ToString(), false);
        }
        // Show the results screen
        ShowScreen(ResultsPanel);
    }

    // Adds one row of 3 text cells to the bottom of the results table.
    private void AddResultsRow(string rank, string name, string score, bool isHeader)
    {
        int row = ResultsGrid.RowDefinitions.Count;   // the next empty row
        ResultsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        // The three cells in this row: rank, name, score
        string[] texts = { rank, name, score };
        for (int col = 0; col < 3; col++)
        {
            TextBlock cell = new()
            {
                Text = texts[col],
                FontSize = 16,
                FontWeight = isHeader ? FontWeight.Bold : FontWeight.Normal,
                Margin = new Thickness(0, 4)
            };
            Grid.SetRow(cell, row);
            Grid.SetColumn(cell, col);
            ResultsGrid.Children.Add(cell);
        }
    }

    // Shows one row for each player chosen in the dropdown, and hides the rest.
    private void ShowPlayerRows()
    {
        int count = PlayerCountBox.SelectedIndex + 1;   // index 0 = 1 player

        for (int i = 0; i < playerRows.Length; i++)
        {
            playerRows[i].IsVisible = i < count;
        }
    }

    // Saves the current game to the save file.
    private void SaveGame()
    {
        if (game == null || game.IsOver)
        {
            StatusText.Text = "There is no game in progress to save.";
            return;
        }

        SaveGameService.Save(game);
        isSavedGame = true; // mark that the current game is now the one in the save file
        hasUnsavedChanges = false;
        StatusText.Text = "Game saved.";
    }

    // Loads the game from the save file and shows it.
    private async void LoadGame()
    {
        // "?" because Load() can return null if there is no save file, so we allow null values in the type of loaded.
        Game? loaded;
        try
        {
            loaded = SaveGameService.Load();
        }
        catch (Exception)
        {
            StatusText.Text = "The save file could not be read.";
            return;
        }

        if (loaded == null)
        {
            StatusText.Text = "No saved game found.";
            return;
        }

        game = loaded;
        isSavedGame = true; // the current game is the one in the save file
        hasUnsavedChanges = false;
        ShowScreen(GamePanel);
        await PlayComputerTurns();
        StatusText.Text = "Game loaded.";
    }

    // Runs when the window is about to close (Exit menu or the window's X button).
    private void OnWindowClosing(object? sender, WindowClosingEventArgs e)
    {
        if (game != null && !game.IsOver && hasUnsavedChanges)
        {
            e.Cancel = true;            // stop the window from closing
            ExitPanel.IsVisible = true; // ask the player instead
        }
    }

    // "Save and exit": save, then close.
    private void OnSaveAndExitClicked(object? sender, RoutedEventArgs e)
    {
        SaveGame();
        Close();
    }

    // "Exit without saving": close anyway.
    private void OnExitWithoutSavingClicked(object? sender, RoutedEventArgs e)
    {
        hasUnsavedChanges = false; //so the window can close without asking again (because onWindowClosing gets called when we try to close the window)
        Close();
    }


    // Updates everything on screen to match the current game state.
    // RefreshScreen() runs after every action: Core changes the data, and RefreshScreen() makes the screen match it.
    private void RefreshScreen()
    {
        if (game == null) return;
        // Clear any status message so that "game saved" disappears when anything is done.
        StatusText.Text = "";
        ScoreSheet sheet = game.CurrentPlayer.Sheet;

        // Update the turn text and rolls left text. If the game is over, hide the rolls left text.
        if (game.IsOver)
        {

            RollsText.Text = "";
        }
        else
        {
            TurnText.Text = $"{game.CurrentPlayer.Name}'s turn  (Round {game.Round} of {Game.TotalRounds})";
            RollsText.Text = $"Rolls left: {game.RollsLeft}";
        }
        RollButton.IsEnabled = game.CanRoll  && !isComputerPlaying;

        LinePanel.Children.Clear();
        TablePanel.Children.Clear();

        for (int i = 0; i < Dice.DiceCount; i++)
        {
            dieViews[i].ShowValue(game.Dice.GetValue(i));
            dieViews[i].ShowHeld(game.Dice.IsHeld(i));
            bool inLine = !game.HasRolled || game.Dice.IsHeld(i);
            if (inLine)
            {
                LinePanel.Children.Add(dieViews[i]);
            }
            else
            {
                TablePanel.Children.Add(dieViews[i]);
            }
        }

        for (int c = 0; c < ScoreSheet.CategoryCount; c++)
        {
            ScoreCategory category = (ScoreCategory)c;
            if (sheet.IsUsed(category))
            {
                // Already scored: show the real score, not clickable
                categoryButtons[c].Content = sheet.GetScore(category).ToString();
                categoryButtons[c].IsEnabled = false;
            }
            else if (game.CanScore)
            {
                // Unused, and the player has rolled: show the preview, clickable
                categoryButtons[c].Content = game.PreviewScore(category).ToString();
                categoryButtons[c].IsEnabled = !isComputerPlaying;
            }
            else
            {
                // Unused, not rolled yet: empty, not clickable
                categoryButtons[c].Content = "";
                categoryButtons[c].IsEnabled = false;
            }
        }
        TotalText.Text = $"Total: {sheet.GetTotal()}";
        GameMenu.IsEnabled = !isComputerPlaying;
    }
}