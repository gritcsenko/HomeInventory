using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

public sealed class DefaultPoolProvider : IPoolProvider
{
    public static IPoolProvider Instance { get; } = new DefaultPoolProvider();

    public IObjectPool<T> Create<T>(IPooledObjectPolicy<T> policy) where T : class => new DefaultObjectPool<T>(policy);
}
