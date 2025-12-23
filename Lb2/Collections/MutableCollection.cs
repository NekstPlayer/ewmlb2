using Lb2.Interfaces;

namespace Lb2.Collections;

public class MutableCollection<T> : IMyCollection<T>
{
    protected readonly List<T> Items = new();

    public virtual void Add(T item)
    {
        Items.Add(item);
    }

    public virtual void Remove(T item)
    {
        Items.Remove(item);
    }

    public IReadOnlyCollection<T> GetItems()
    {
        return Items;
    }
}