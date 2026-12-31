namespace HomeInventory.Domain.Primitives;

public static class ObjectPoolExtensions
{
    public static PooledObject<T> GetScoped<T>(this IObjectPool<T> pool)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(pool);
        return new(pool, pool.Get());
    }
}
