using System.Collections.Concurrent;
using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

internal sealed class DefaultObjectPool<T> : ObjectPool<T>, IObjectPool<T>
    where T : class
{
    private readonly ConcurrentQueue<T> _pool;
    private readonly IPooledObjectPolicy<T> _policy;
    private readonly InterlockedValue<T> _fastItem = new();

    public DefaultObjectPool(IPooledObjectPolicy<T>? policy = null)
        : this(new(), policy ?? DefaultPooledObjectPolicy<T>.Instance)
    {
    }

    private DefaultObjectPool(ConcurrentQueue<T> pool, IPooledObjectPolicy<T> policy)
    {
        _pool = pool;
        _policy = policy;
    }

    public int Count => FastItemCount + _pool.Count;

    public int Capacity
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value, 0);
            field = value;
            TrimExcess();
        }
    } = Environment.ProcessorCount * 2;

    private int FastItemCount => _fastItem.HasValue ? 1 : 0;

    public int Fill(int requestedCount)
    {
        var freeCapacity = Capacity - Count;
        var availableCount = Math.Min(requestedCount, freeCapacity);
        var addedCount = _policy.Create(availableCount)
            .TakeWhile(EnqueueOrDiscard)
            .Count();
        TrimExcess();
        return addedCount;
    }

    public void Clear()
    {
        Trim(0);
        _fastItem.TakeOrNone().IfSome(Discard);
    }

    public override T Get() => _fastItem.TakeOrNone().Coalesce(_pool.DequeueOrNone).Or(_policy.Create);

    public override void Return(T obj)
    {
        if (_policy.Return(obj).Else(() => Discard(obj)) && EnqueueOrDiscard(obj))
        {
            TrimExcess();
        }
    }

    private void TrimExcess() => Trim(Capacity);

    private void Trim(int desiredCount)
    {
        while (Count > desiredCount && _pool.DequeueOrNone().IfSome(Discard))
        {
            Functional.None(this);
        }
    }

    private bool EnqueueOrDiscard(T obj)
    {
        if (!_fastItem.HasValue && _fastItem.TrySet(obj))
        {
            return true;
        }

        if (Count < Capacity)
        {
            _pool.Enqueue(obj);
            return true;
        }

        Discard(obj);
        return false;
    }

    private static void Discard(T obj)
    {
        if (obj is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}
