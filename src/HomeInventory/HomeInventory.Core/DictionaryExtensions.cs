using System.Runtime.InteropServices;

namespace HomeInventory.Core;

public static class DictionaryExtensions
{
    extension<TKey, TValue>(Dictionary<TKey, TValue> dictionary)
        where TKey : notnull
        where TValue : notnull
    {
        public TResult GetOrAdd<TResult>(TKey key, Func<TKey, TResult> createValueFunc)
            where TResult : TValue
        {
            ref var val = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out var exists);
            if (exists)
            {
                return val is TResult existingValue
                    ? existingValue
                    : throw new InvalidCastException($"The value of the key {key} is not of type {typeof(TResult).GetFormattedName()}.");
            }

            try
            {
                var newValue = createValueFunc(key);
                val = newValue;
                return newValue;
            }
            catch
            {
                dictionary.Remove(key);
                throw;
            }
        }

        public async ValueTask<TResult> GetOrAddAsync<TResult>(TKey key, Func<TKey, Task<TResult>> createValueFunc)
            where TResult : TValue
        {
            // Cannot use CollectionsMarshal with async due to ref variables not crossing await boundaries
            if (dictionary.TryGetValue(key, out var existingValue))
            {
                return (TResult)existingValue;
            }

            var newValue = await createValueFunc(key);
            dictionary[key] = newValue;
            return newValue;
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
