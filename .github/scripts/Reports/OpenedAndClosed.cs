namespace HomeInventory.Scripts.Reports;

public sealed record OpenedAndClosed(MonthlyActivity Opened, MonthlyActivity Closed)
{
    public OpenedAndClosed(IReadOnlyCollection<Issue> items, DateTimeOffset now)
        : this(new MonthlyActivity(items.Opened(), now), new MonthlyActivity(items.Closed(), now))
    {
    }

    public double Ratio => Divide(Opened.Total, Closed.Total);

    public double RatioBefore => Divide(Opened.TotalBefore, Closed.TotalBefore);

    private static double Divide(int opened, int closed) => closed == 0 ? 0 : ((double)opened / closed).RoundToHundredth();
}
