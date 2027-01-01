using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

public class FunctionPooledObjectPolicy<T>(Func<T> create, Func<T, bool> reset) : PooledObjectPolicy<T>
    where T : class
{
    private readonly Func<T> _create = create;
    private readonly Func<T, bool> _reset = reset;

    public FunctionPooledObjectPolicy(Func<T> create, Action<T> reset)
        : this(create, Functional.ToFunc(reset, true))
    {
    }

    public override T Create() => _create();

    public override bool Return(T obj) => _reset(obj);
}
