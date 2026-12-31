namespace HomeInventory.Domain.Primitives.Pools;

internal class FunctionPooledObjectPolicy<T>(Func<T> create, Action<T> reset) : IPooledObjectPolicy<T>
    where T : class
{
    private readonly Func<T> _create = create;
    private readonly Action<T> _reset = reset;

    public T Create() => _create();

    public bool Return(T obj)
    {
        _reset(obj);
        return true;
    }
}
