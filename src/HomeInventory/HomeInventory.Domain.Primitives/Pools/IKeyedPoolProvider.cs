using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

public interface IKeyedPoolProvider<in TKey>
    where TKey : notnull
{
    IObjectPool<T> Create<T>(TKey key, IPooledObjectPolicy<T> policy) where T : class;
}
