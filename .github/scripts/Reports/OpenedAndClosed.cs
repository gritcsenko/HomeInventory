namespace HomeInventory.Scripts.Reports;

public sealed record OpenedAndClosed(MonthlyActivity Opened, MonthlyActivity Closed)
{
    public OpenedAndClosed(IReadOnlyCollection<Issue> items, DateTimeOffset now)
        : this(new MonthlyActivity(items.Opened(), now), new MonthlyActivity(items.Closed(), now))
    {
    }

    /// <summary>For each day, how many more items were opened than closed since the first day.</summary>
    public IEnumerable<int> RunningDifferences
    {
        get
        {
            var sum = 0;
            foreach (var (opened, closed) in Opened.All.Zip(Closed.All))
            {
                sum += opened - closed;
                yield return sum;
            }
        }
    }
}
