using System.Collections.Concurrent;

namespace HomeInventory.Core;

public static class QueueExtensions
{
    extension<T>(ConcurrentQueue<T> queue)
    {
        public Optional<T> DequeueOrNone() => queue.TryDequeue(out var value) ? value : None.Default;
    }
}
