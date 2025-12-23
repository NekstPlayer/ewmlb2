namespace Lb2.Interfaces;

public interface IMyCollection<T>
{
    void Add(T item);
    void Remove(T item);
    IReadOnlyCollection<T> GetItems();
}
