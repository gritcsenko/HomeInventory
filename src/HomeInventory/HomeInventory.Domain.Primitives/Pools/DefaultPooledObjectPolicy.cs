namespace HomeInventory.Domain.Primitives.Pools;

internal sealed class DefaultPooledObjectPolicy<T> : FunctionPooledObjectPolicy<T>
    where T : class
{
    private DefaultPooledObjectPolicy()
        : base(Activator.CreateInstance<T>, Functional.None)
    {
    }

    public static IPooledObjectPolicy<T> Instance { get; } = new DefaultPooledObjectPolicy<T>();
}
