using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

internal sealed class DefaultObjectPool<T> : IObjectPool<T>
    where T : class
{
    private readonly Queue<T> _pool;
    private readonly IPooledObjectPolicy<T> _policy;

    public DefaultObjectPool(IPooledObjectPolicy<T>? policy = null)
        : this(new(), policy ?? DefaultPooledObjectPolicy<T>.Instance)
    {
    }

    private DefaultObjectPool(Queue<T> pool, IPooledObjectPolicy<T> policy)
    {
        _pool = pool;
        _policy = policy;
    }

    public int Count => _pool.Count;

    public void Fill(int count)
    {
        _pool.EnsureCapacity(Count + count);
        foreach (var item in _policy.Create(count))
        {
            _pool.Enqueue(item);
        }
    }

    public void Clear() => _pool.Clear();

    public T Get() =>
        _pool.TryDequeue(out var value)
            ? value
            : _policy.Create();

    public void Return(T obj)
    {
        if (_policy.Return(obj))
        {
            _pool.Enqueue(obj);
        }
    }
}
