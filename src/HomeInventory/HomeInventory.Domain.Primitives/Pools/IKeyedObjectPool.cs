namespace HomeInventory.Domain.Primitives.Pools;

public interface IKeyedObjectPool<TKey, T> : IObjectPool
    where TKey : notnull
    where T : class
{
    IReadOnlyCollection<TKey> Keys { get; }

    IObjectPool<T> GetPool(TKey key);
}
