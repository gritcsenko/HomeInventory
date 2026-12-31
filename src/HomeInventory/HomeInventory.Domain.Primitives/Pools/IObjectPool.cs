namespace HomeInventory.Domain.Primitives.Pools;

public interface IObjectPool
{
    int Count { get; }

    void Clear();
}

public interface IObjectPool<T> : IObjectPool
    where T : class
{
    T Get();

    void Return(T obj);

    void Fill(int count);
}
