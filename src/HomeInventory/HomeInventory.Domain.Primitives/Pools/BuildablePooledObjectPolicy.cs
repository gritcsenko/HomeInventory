using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

public abstract class BuildablePooledObjectPolicy<T, TBuilder> : IPooledObjectPolicy<T>
    where T : class, IBuildableObject<T, TBuilder>
    where TBuilder : IObjectBuilder<T>
{
    public T Create()
    {
        var builder = T.CreateBuilder();
        OnObjectCreate(builder);
        return builder.Build().ThrowIfFailed();
    }

    public abstract bool Return(T obj);

    protected abstract void OnObjectCreate(TBuilder builder);
}
