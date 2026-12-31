namespace HomeInventory.Domain.Primitives;

public class KeyedObjectPool<TKey, T>(Func<TKey, IObjectPool<T>> poolFactory) : IKeyedObjectPool<TKey, T>
    where TKey : IEquatable<TKey>
    where T : class
{
    private readonly Dictionary<TKey, IObjectPool<T>> _pools = [];
    private readonly Func<TKey, IObjectPool<T>> _poolFactory = poolFactory;

    public int Count => _pools.Values.Sum(pool => pool.Count);

    public IReadOnlyCollection<TKey> Keys => _pools.Keys;

    public void Clear()
    {
        foreach (var pool in _pools.Values)
        {
            pool.Clear();
        }
    }

    public IObjectPool<T> GetPool(TKey key) => _pools.GetOrAdd(key, _poolFactory);
}
