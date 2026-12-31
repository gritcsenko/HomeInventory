using System.Collections.Concurrent;
using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

public class KeyedObjectPool<TKey, T>(IKeyedPoolProvider<TKey> provider, IPooledObjectPolicy<T> policy) : IKeyedObjectPool<TKey, T>
    where TKey : notnull
    where T : class
{
    private readonly IKeyedPoolProvider<TKey> _provider = provider;
    private readonly IPooledObjectPolicy<T> _policy = policy;
    private readonly ConcurrentDictionary<TKey, IObjectPool<T>> _pools = [];

    public int Count => _pools.Values.Sum(pool => pool.Count);

    public IReadOnlyCollection<TKey> Keys => _pools.Keys.AsReadOnly();

    public void Clear()
    {
        foreach (var pool in _pools.Values)
        {
            pool.Clear();
        }
    }

    public IObjectPool<T> GetPool(TKey key) => _pools.GetOrAdd(key, CreatePool);

    private IObjectPool<T> CreatePool(TKey key) => _provider.Create(key, _policy);
}
