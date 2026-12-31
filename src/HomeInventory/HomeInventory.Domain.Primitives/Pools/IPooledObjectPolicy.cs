namespace HomeInventory.Domain.Primitives.Pools;

public interface IPooledObjectPolicy<T>
    where T : class
{
    T Create();

    bool Return(T obj);
}
