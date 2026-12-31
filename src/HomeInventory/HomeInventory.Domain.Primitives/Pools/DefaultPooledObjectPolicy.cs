using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

public sealed class DefaultPooledObjectPolicy<T> : FunctionPooledObjectPolicy<T>
    where T : class
{
    private DefaultPooledObjectPolicy()
        : base(Activator.CreateInstance<T>, OnReset)
    {
    }

    public DefaultPooledObjectPolicy(params object?[] args)
        : base(() => ReflectionMethods.CreateInstance<T>(args), OnReset)
    {
    }

    public static IPooledObjectPolicy<T> Instance { get; } = new DefaultPooledObjectPolicy<T>();

    private static bool OnReset(T arg) => (arg as IResettable)?.TryReset() ?? true;
}
