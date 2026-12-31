namespace HomeInventory.Domain.Primitives;

public interface IKeyedObjectPool<TKey, T> : IObjectPool
    where TKey : IEquatable<TKey>
    where T : class
{
    IReadOnlyCollection<TKey> Keys { get; }

    IObjectPool<T> GetPool(TKey key);
}
