using GameLibrary.Interfaces;

namespace GameLibrary.Algorithms;

// .NET's List.Sort (introsort, O(n log n)), used for comparison with bubble sort.
public class BuiltInSortStrategy<T> : ISortStrategy<T>
{
    public string Name => "Built-in List.Sort";

    public List<T> Sort(IEnumerable<T> items, Comparison<T> comparison)
    {
        var list = items.ToList();
        list.Sort(comparison);
        return list;
    }
}