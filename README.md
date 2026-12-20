# Yahtzee
 
A desktop Yahtzee game written in C# with .NET 10 and Avalonia UI. It supports single-player and hotseat multiplayer games with human or AI players, saving and resuming games, and an SQLite database of completed games with high scores.
 
Developed as coursework for F20SC Industrial Programming at Heriot-Watt University.
<table align="center">
  <tr>
    <td align="center">
      <img src="assets/game_screen.png" alt="Yahtzee game screen" width="600">
    </td>
  </tr>
  <tr>
    <td align="center"><em>The game screen: dice, playing table, score card</em></td>
  </tr>
</table>
 
## Features
 
- **Single-player and multiplayer:** 1 to 4 players taking turns on the same computer (hotseat). Each player can be human or AI.
- **Clear turn display:** shows whose turn it is, the current round and the number of rolls left.
- **Holding dice:** dice start in a line, move to the playing table when rolled, and return to the line (highlighted in orange) when held, so it is always clear which dice will be re-rolled.
- **Score preview:** after every roll, each unused category shows the score the current dice would give.
- **AI opponents:** computer players take their turns step by step, so each roll and hold is visible on the board.
- **Save and load:** save a game at any point and resume it later from exactly the same position. When closing with unsaved changes, the game offers to save first.
- **Results summary:** at the end of a game, players are listed in order of score.
- **High scores:** every completed game is recorded with its date. View the top 5 scores overall, or the top 5 for a particular player.
 
## Rules
 
The game follows a simplified version of Yahtzee:
 
- A game has 13 rounds. In each round, a player may roll five dice up to three times, holding any dice between rolls.
- After rolling, the player must score in one of 13 categories. Each category can be used only once.
- If the dice do not fit the chosen category, it scores 0.
- A player's total is the sum of their 13 boxes. There are no bonuses.
 
| Category | Requirement | Score |
|---|---|---|
| Aces to Sixes | Any | Sum of the dice showing that number |
| Three of a Kind | At least three dice the same | Sum of all dice |
| Four of a Kind | At least four dice the same | Sum of all dice |
| Full House | Three of one number and two of another | 25 |
| Small Straight | Four sequential dice | 30 |
| Large Straight | Five sequential dice | 40 |
| Yahtzee | All five dice the same | 50 |
| Chance | Any | Sum of all dice |
 
A Yahtzee does not count as a Full House.
 
## Tech stack
 
| Purpose | Technology |
|---|---|
| Language and runtime | C#, .NET 10 |
| GUI | [Avalonia UI](https://avaloniaui.net/) (cross-platform) |
| Database | SQLite via [Microsoft.Data.Sqlite](https://learn.microsoft.com/dotnet/standard/data/sqlite/) |
| Save files | JSON via System.Text.Json (built into .NET) |
| Unit tests | [xUnit](https://xunit.net/) |
 
## Project structure
 
```
Yahtzee/
├── Yahtzee.Game/                 the game
│   ├── Core/                     game rules (no GUI, file or database code)
│   ├── Services/                 save file and database
│   ├── UI/                       window and custom die control
│   ├── data/                     created at run time: saved game and database
│   ├── App.axaml, App.axaml.cs, Program.cs   application start-up
│   └── Yahtzee.csproj            project settings and dependencies
└── Yahtzee.Tests/                xUnit unit tests for the core rules
```
 
The code is organised into three layers:
 
- **Core:** the game rules: dice, scoring, scorecards, players, turn management and the AI strategy.
- **Services:** saving and loading games (`SaveGameService`) and the high-score database (`GameDatabase`).
- **UI:** the Avalonia window, which translates user input into calls on the `Game` class and redraws the screen.
 
Dependencies only point downwards: the UI uses Services and Core, Services use Core, and Core depends on neither.
 
## Getting started
 
### Requirements
 
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
 
NuGet packages are restored automatically on the first build.
 
### Build and run
 
From the `Yahtzee.Game` folder:
 
```bash
dotnet build
dotnet run
```
 
### Run the tests
 
From the main `Yahtzee` folder:
 
```bash
dotnet test Yahtzee.Tests
```
 
### Publish a standalone Windows executable
 
From the `Yahtzee.Game` folder:
 
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```
 
The executable is created in `Yahtzee.Game/bin/Release/net10.0/win-x64/publish/Yahtzee.exe`. It includes the .NET runtime and all dependencies, so nothing else needs to be installed.
 
## How to play
 
1. On the start screen, choose the number of players, enter a name for each, and tick **AI** for computer players.
2. Click **Roll dice**. Click any die to hold it, then roll again (up to three rolls per turn).
3. Click a category on the scorecard to score it. The turn passes to the next player.
4. Use the **Game** menu to start a new game, save, load, view high scores or exit.
 
## Data storage
 
All data is stored in a `data` folder next to the program, created automatically:
 
| File | Contents |
|---|---|
| `data/yahtzee_save.json` | One unfinished game, so it can be resumed. Deleted when that game is completed. |
| `data/yahtzee.db` | SQLite database of every completed game: the date, and each player's name and score. |
 
The database has two tables: `Games` (one row per completed game, with the date) and `Results` (one row per player per game, linked to its game).
 
## Testing
 
The test project covers the most important rules:
 
- scoring for each category, including edge cases such as a Yahtzee not counting as a Full House;
- the scorecard (recording scores, totals, and refusing to use a box twice);
- the dice (holding and releasing);
- the turn rules (three rolls per turn, rolling before scoring, passing turns and ending after 13 rounds);
- the AI (choosing the best category and only making legal moves);
- saving and loading (a game comes back exactly as it was saved).
 
## Author
 
Rhea Menezes
 
