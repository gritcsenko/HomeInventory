namespace HomeInventory.Scripts.Reports;

public static class IssueExtensions
{
    extension(IEnumerable<Issue> items)
    {
        public IEnumerable<Contribution> Opened() => items.Select(static item => new Contribution(item.User, item.CreatedAt));

        public IEnumerable<Contribution> Closed()
        {
            foreach (var item in items)
            {
                if (item.ClosedAt is { } closedAt)
                {
                    yield return new(item.User, closedAt);
                }
            }
        }

        /// <summary>Counts the issues of the most common types.</summary>
        public IReadOnlyCollection<(string Name, int Count)> CountByType(int count) =>
            items.Select(static item => item.Type?.Name ?? "No type").FindMostCommon(count);

        /// <summary>Counts the issues of the most common areas. An issue with several areas counts in each of them.</summary>
        public IReadOnlyCollection<(string Name, int Count)> CountByArea(int count) =>
            items.SelectMany(static item => item.Areas.DefaultIfEmpty("No area")).FindMostCommon(count);
    }

    extension(IEnumerable<string> names)
    {
        private IReadOnlyCollection<(string Name, int Count)> FindMostCommon(int count) =>
        [
            .. names
                .GroupBy(static name => name)
                .LargestFirst()
                .Take(count)
                .Select(static group => (group.Key, group.Count())),
        ];
    }
}
