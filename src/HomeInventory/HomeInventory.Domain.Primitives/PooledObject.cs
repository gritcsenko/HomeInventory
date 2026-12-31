namespace HomeInventory.Domain.Primitives;

public readonly record struct PooledObject<T>(IObjectPool<T> Pool, T Value) : IDisposable
    where T : class
{
    public void Dispose() => Pool.Return(Value);
}
