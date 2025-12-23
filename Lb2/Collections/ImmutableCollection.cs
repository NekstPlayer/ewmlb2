using Lb2.Interfaces;

namespace Lb2.Collections;

public class ImmutableCollection<T> : IMyCollection<T>
{
    protected readonly List<T> Items;

    public ImmutableCollection(IEnumerable<T> items)
    {
        Items = new List<T>(items);
    }

    public void Add(T item)
    {
        throw new InvalidOperationException("Immutable collection cannot be modified.");
    }

    public void Remove(T item)
    {
        throw new InvalidOperationException("Immutable collection cannot be modified.");
    }

    public IReadOnlyCollection<T> GetItems()
    {
        return new List<T>(Items);
    }
}