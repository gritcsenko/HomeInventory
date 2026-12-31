namespace HomeInventory.Domain.Primitives;

public static class PoolObjectActivatorExtensions
{
    extension<T>(IPoolObjectActivator<T> activator) where T : class
    {
        public IEnumerable<T> Pull(int count)
        {
            ArgumentNullException.ThrowIfNull(activator);
            return activator.PullInternal(count);
        }

        private IEnumerable<T> PullInternal(int count)
        {
            for (var i = 0; i < count; i++)
            {
                yield return activator.Pull();
            }
        }
    }
}
