namespace HomeInventory.Domain.Primitives;

public static class PoolExtensions
{
    public static PoolHandle<T> PullScoped<T>(this IPool<T> pool)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(pool);
        return new(pool, pool.Pull());
    }
}
