namespace HomeInventory.Domain.Primitives.Pools;

public static class ObjectPoolExtensions
{
    public static PooledObject<T> GetScoped<T>(this IObjectPool<T> pool)
        where T : class =>
        new(pool, pool.Get());
}
