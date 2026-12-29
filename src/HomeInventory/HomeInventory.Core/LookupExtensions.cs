namespace HomeInventory.Core;

public static class LookupExtensions
{
    extension<TKey, TElement>(ILookup<TKey, TElement> lookup)
    {
        public IEnumerable<TElement> Flatten() => lookup.SelectMany(static grouping => grouping);
    }
}
