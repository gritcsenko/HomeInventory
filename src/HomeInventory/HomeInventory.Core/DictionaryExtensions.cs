namespace HomeInventory.Core;

public static class DictionaryExtensions
{
    extension<TKey, TValue>(Dictionary<TKey, TValue> dictionary)
        where TKey : notnull
        where TValue : notnull
    {
        public TResult GetOrAdd<TResult>(TKey key, Func<TKey, TResult> createValueFunc)
            where TResult : TValue =>
            dictionary.TryGetValue(key, out var existingValue)
                ? (TResult)existingValue
                : dictionary.Set(key, createValueFunc(key));

        public async ValueTask<TResult> GetOrAddAsync<TResult>(TKey key, Func<TKey, Task<TResult>> createValueFunc)
            where TResult : TValue =>
            dictionary.TryGetValue(key, out var existingValue)
                ? (TResult)existingValue
                : dictionary.Set(key, await createValueFunc(key));

        private TResult Set<TResult>(TKey key, TResult value)
            where TResult : TValue
        {
            dictionary[key] = value;
            return value;
        }
    }

    extension<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> dictionary)
        where TKey : notnull
    {
        public Optional<TValue> GetValueOrNone(TKey key)
        {
            if (dictionary.TryGetValue(key, out var value))
            {
                return value;
            }

            return None.Default;
        }
    }
}
