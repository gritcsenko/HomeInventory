namespace HomeInventory.Scripts.Reports;

public static class GroupingExtensions
{
    extension<T>(IEnumerable<IGrouping<string, T>> groups)
    {
        /// <summary>Sorts groups by size, then by name.</summary>
        public IEnumerable<IGrouping<string, T>> LargestFirst() =>
            groups.OrderByDescending(static group => group.Count()).ThenBy(static group => group.Key, StringComparer.Ordinal);
    }
}
