namespace HomeInventory.Scripts.Reports;

public static class IssueExtensions
{
    extension(IEnumerable<Issue> items)
    {
        public IEnumerable<Contribution> Opened() => items.Select(static item => new Contribution(item.User, item.CreatedAt));

        public IEnumerable<Contribution> Closed() =>
            items.Where(static item => item.ClosedAt is not null).Select(static item => new Contribution(item.User, item.ClosedAt!.Value));
    }
}
