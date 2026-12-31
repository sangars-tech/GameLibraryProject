using GameLibrary.Interfaces;
using GameLibrary.Models;

namespace GameLibrary.Services;

public class ReportService
{
    private readonly ISortStrategy<Player> _sorter;

    // The sorting algorithm is chosen by whoever creates the service (Strategy pattern).
    public ReportService(ISortStrategy<Player> sorter) => _sorter = sorter;

    // b compared with a gives descending order; ties are ordered by ID.
    public List<Player> MostActive(IEnumerable<Player> players, int count = 5) =>
        _sorter.Sort(players, (a, b) =>
        {
            int result = b.TotalHours.CompareTo(a.TotalHours);
            return result != 0 ? result : a.Id.CompareTo(b.Id);
        }).Take(count).ToList();

    public List<Player> TopScores(IEnumerable<Player> players, int count = 5) =>
        _sorter.Sort(players, (a, b) =>
        {
            int result = b.BestScore.CompareTo(a.BestScore);
            return result != 0 ? result : a.Id.CompareTo(b.Id);
        }).Take(count).ToList();

    public List<Player> ById(IEnumerable<Player> players) =>
        _sorter.Sort(players, (a, b) => a.Id.CompareTo(b.Id));
}