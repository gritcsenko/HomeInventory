namespace HomeInventory.Domain.Primitives.Pools;

public interface IObjectPool
{
    int Count { get; }

    void Clear();
}

public interface IObjectPool<T> : IObjectPool
    where T : class
{
    int Capacity { get; set; }

    T Get();

    void Return(T obj);

    int Fill(int requestedCount);
}
