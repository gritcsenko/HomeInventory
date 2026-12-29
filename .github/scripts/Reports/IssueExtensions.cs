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
    }
}
