using GameLibrary.Interfaces;

namespace GameLibrary.Algorithms;

// Manual sort: O(n^2) worst case, O(n) if already sorted.
public class BubbleSortStrategy<T> : ISortStrategy<T>
{
    public string Name => "Bubble sort";

    public List<T> Sort(IEnumerable<T> items, Comparison<T> comparison)
    {
        var list = items.ToList(); // copy, so the original is not changed
        for (int end = list.Count - 1; end > 0; end--)
        {
            bool swapped = false;
            for (int i = 0; i < end; i++)
            {
                if (comparison(list[i], list[i + 1]) > 0)
                {
                    (list[i], list[i + 1]) = (list[i + 1], list[i]);
                    swapped = true;
                }
            }
            if (!swapped) break; // no swaps means the list is sorted
        }
        return list;
    }
}