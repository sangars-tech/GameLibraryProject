namespace GameLibrary.Interfaces;

// Strategy pattern: every sorting algorithm follows the same contract.
public interface ISortStrategy<T>
{
    string Name { get; }
    List<T> Sort(IEnumerable<T> items, Comparison<T> comparison);
}