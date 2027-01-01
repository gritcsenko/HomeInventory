using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

public interface IPoolProvider
{
    IObjectPool<T> Create<T>(IPooledObjectPolicy<T> policy) where T : class;
}
