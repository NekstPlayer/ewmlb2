namespace Lb2.Collections;

public class SortedSet<T> : MutableCollection<T> where T : IComparable<T>
{
    public override void Add(T item)
    {
        base.Add(item);
        Items.Sort();
    }
}