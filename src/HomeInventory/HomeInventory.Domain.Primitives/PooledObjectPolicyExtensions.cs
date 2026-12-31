namespace HomeInventory.Domain.Primitives;

public static class PooledObjectPolicyExtensions
{
    extension<T>(IPooledObjectPolicy<T> policy) where T : class
    {
        public IEnumerable<T> Create(int count)
        {
            ArgumentNullException.ThrowIfNull(policy);
            return policy.CreateInternal(count);
        }

        private IEnumerable<T> CreateInternal(int count)
        {
            for (var i = 0; i < count; i++)
            {
                yield return policy.Create();
            }
        }
    }
}
