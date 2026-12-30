namespace HomeInventory.Core;

public static class ScopeAccessorExtensions
{
    extension(IScopeAccessor scopeAccessor)
    {
        public TContext GetRequiredContext<TContext>()
            where TContext : class =>
            scopeAccessor
                .GetScope<TContext>()
                .Get()
                .ThrowIfNone(static () => new InvalidOperationException($"Required context of type {typeof(TContext).FullName} not found"));
    }
}
