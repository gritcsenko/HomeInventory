using Disposable = System.Reactive.Disposables.Disposable;

namespace HomeInventory.Tests.Framework;

public static class LazyExtensions
{
    extension<TDisposable>(Lazy<TDisposable> lazy)
        where TDisposable : IDisposable
    {
        public IDisposable ToDisposable() =>
            Disposable.Create(lazy.DisposeIfCreated);

        private void DisposeIfCreated()
        {
            if (lazy.IsValueCreated)
            {
                lazy.Value.Dispose();
            }
        }
    }
}
