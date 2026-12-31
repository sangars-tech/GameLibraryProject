using GameLibrary.Models;

namespace GameLibrary.Algorithms;

public static class PlayerSearch
{
    // Binary search, O(log n). The list MUST already be sorted by ID.
    public static Player? BinarySearchById(IReadOnlyList<Player> sorted, int id)
    {
        int low = 0, high = sorted.Count - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            if (sorted[mid].Id == id) return sorted[mid];
            if (sorted[mid].Id < id) low = mid + 1;
            else high = mid - 1;
        }
        return null;
    }

    // Linear search, O(n). Works on unsorted data and allows partial names.
    public static List<Player> LinearSearchByUsername(IEnumerable<Player> players, string term)
    {
        var matches = new List<Player>();
        foreach (var p in players)
            if (p.Username.Contains(term.Trim(), StringComparison.OrdinalIgnoreCase))
                matches.Add(p);
        return matches;
    }
}