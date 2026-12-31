namespace HomeInventory.Domain.Primitives;

internal sealed class Pool<T> : IPool<T>
    where T : class
{
    private readonly Queue<T> _pool;
    private readonly IPoolObjectActivator<T> _activator;

    public Pool(IPoolObjectActivator<T>? activator = null)
        : this(new(), activator ?? DefaultPoolObjectActivator<T>.Instance)
    {
    }

    private Pool(Queue<T> pool, IPoolObjectActivator<T> activator)
    {
        _pool = pool;
        _activator = activator;
    }

    public int Count => _pool.Count;

    public void Fill(int count)
    {
        _pool.EnsureCapacity(Count + count);
        foreach (var item in _activator.Pull(count))
        {
            _pool.Enqueue(item);
        }
    }

    public void Clear() => _pool.Clear();

    public T Pull() =>
        _pool.TryDequeue(out var value)
            ? value
            : _activator.Pull();

    public void Push(T obj)
    {
        _activator.Push(obj);
        _pool.Enqueue(obj);
    }
}
