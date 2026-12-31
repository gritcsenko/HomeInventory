namespace HomeInventory.Domain.Primitives;

public interface IPooledObjectPolicy<T>
    where T : class
{
    T Create();

    bool Return(T obj);
}
