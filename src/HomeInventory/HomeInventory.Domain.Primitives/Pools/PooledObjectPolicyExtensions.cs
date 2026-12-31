using Microsoft.Extensions.ObjectPool;

namespace HomeInventory.Domain.Primitives.Pools;

public static class PooledObjectPolicyExtensions
{
    extension<T>(IPooledObjectPolicy<T> policy) where T : class
    {
        public IEnumerable<T> Create(int count) => policy.CreateInternal(count);

        private IEnumerable<T> CreateInternal(int count)
        {
            for (var i = 0; i < count; i++)
            {
                yield return policy.Create();
            }
        }
    }
}
