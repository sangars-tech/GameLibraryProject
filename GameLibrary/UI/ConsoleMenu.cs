using System.Diagnostics;
using GameLibrary.Algorithms;
using GameLibrary.Exceptions;
using GameLibrary.Interfaces;
using GameLibrary.Models;
using GameLibrary.Patterns;
using GameLibrary.Services;

namespace GameLibrary.UI;

public class ConsoleMenu
{
    private readonly PlayerManager _manager;
    private readonly ILogger _logger;
    private readonly ReportService _reports = new(new BubbleSortStrategy<Player>());

    public ConsoleMenu(PlayerManager manager, ILogger logger)
    {
        _manager = manager;
        _logger = logger;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n             === Game Library & Player Stats ===");
            Console.WriteLine("1. Add player        2. Record session   3. Correct stats");
            Console.WriteLine("4. Rename player     5. Search by ID     6. Search by username");
            Console.WriteLine("7. Most active       8. Top scores       9. Compare sorts");
            Console.WriteLine("10. List all         0. Exit");

            int choice = InputHelper.ReadInt("Choice: ");
            if (choice == 0) return;

            try { Handle(choice); }
            catch (Exception ex) when (ex is PlayerNotFoundException or DuplicatePlayerException
                                       or ArgumentException or DataStoreException)
            {
                // One central place handles expected errors, so the menu keeps running.
                Console.WriteLine($"Error: {ex.Message}");
                _logger.Log($"ERROR: {ex.Message}");
            }
        }
    }

    private void Handle(int choice)
    {
        switch (choice)
        {
            case 1: AddPlayer(); break;
            case 2: RecordSession(); break;
            case 3: CorrectStats(); break;
            case 4:
                _manager.Rename(ReadId(), InputHelper.ReadText("New username: "));
                Console.WriteLine("Player renamed.");
                break;
            case 5: SearchById(); break;
            case 6: SearchByUsername(); break;
            case 7: Report("Most active report", _reports.MostActive(_manager.Players)); break;
            case 8: Report("Top scores report", _reports.TopScores(_manager.Players)); break;
            case 9: CompareSorts(); break;
            case 10: Show(_reports.ById(_manager.Players)); break;
            default: Console.WriteLine("Unknown option."); break;
        }
    }

    private static int ReadId() => InputHelper.ReadInt("Player ID: ", 1);

    private void AddPlayer()
    {
        int id = InputHelper.ReadInt("New ID: ", 1);
        string name = InputHelper.ReadText("Username: ");
        int type = InputHelper.ReadInt("Type (1 = Casual, 2 = Pro): ", 1);
        if (type > 2) throw new ArgumentException("Type must be 1 or 2.");

        string? team = type == 2 ? InputHelper.ReadText("Team name: ") : null;
        var kind = type == 2 ? PlayerKind.Pro : PlayerKind.Casual;
        _manager.AddPlayer(kind, id, name, team);
        Console.WriteLine("Player added.");
    }

    // The ID and game are checked straight away, before asking for any numbers.
    private void RecordSession()
    {
        var player = _manager.GetPlayer(ReadId()); // throws at once if the ID is wrong
        string game = InputHelper.ReadText("Game: ");

        if (player.FindStat(game) is null)
        {
            string answer = InputHelper.ReadText($"No record for {game}. Add as a new game? (y/n): ");
            if (!answer.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Nothing recorded.");
                return;
            }
        }

        _manager.RecordSession(player.Id, game,
            InputHelper.ReadHours("Hours played: "), InputHelper.ReadInt("Score: "));
        Console.WriteLine("Session recorded.");
    }

    private void CorrectStats()
    {
        var player = _manager.GetPlayer(ReadId());
        string game = InputHelper.ReadText("Game: ");
        if (player.FindStat(game) is null)
            throw new ArgumentException($"No record for {game}.");

        _manager.UpdateStat(player.Id, game,
            InputHelper.ReadHours("Correct total hours: "), InputHelper.ReadInt("Correct high score: "));
        Console.WriteLine("Stats corrected.");
    }

    private void SearchById()
    {
        int id = ReadId();
        _logger.Log($"Searched for ID {id}.");

        // Binary search needs sorted data; the O(n log n) built-in sort is used to prepare it.
        var sorted = new BuiltInSortStrategy<Player>().Sort(_manager.Players, (a, b) => a.Id.CompareTo(b.Id));
        var player = PlayerSearch.BinarySearchById(sorted, id) ?? throw new PlayerNotFoundException(id);

        Console.WriteLine(player.Describe());
        foreach (var s in player.Stats)
            Console.WriteLine($"   {s.GameName}: {s.HoursPlayed:0.#} hrs, high score {s.HighScore}");
    }

    private void SearchByUsername()
    {
        string term = InputHelper.ReadText("Username (or part of it): ");
        _logger.Log($"Searched for username '{term}'.");
        Show(PlayerSearch.LinearSearchByUsername(_manager.Players, term));
    }

    private void Report(string name, List<Player> players)
    {
        _logger.Log($"Viewed: {name}.");
        Show(players);
    }

    private static void Show(List<Player> players)
    {
        if (players.Count == 0) Console.WriteLine("No players found.");
        foreach (var p in players) Console.WriteLine(p.Describe());
    }

    // Times both strategies on the same real data.
    private void CompareSorts()
    {
        ISortStrategy<Player>[] sorters =
            { new BubbleSortStrategy<Player>(), new BuiltInSortStrategy<Player>() };

        foreach (var sorter in sorters)
        {
            var timer = Stopwatch.StartNew();
            var result = sorter.Sort(_manager.Players, (a, b) => b.TotalHours.CompareTo(a.TotalHours));
            timer.Stop();
            Console.WriteLine($"\n{sorter.Name}: {result.Count} players in {timer.Elapsed.TotalMilliseconds:0.###} ms");
            Show(result.Take(3).ToList());
        }
    }
}