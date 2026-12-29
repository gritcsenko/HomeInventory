namespace HomeInventory.Scripts.Reports;

public sealed record OpenedAndClosed(MonthlyActivity Opened, MonthlyActivity Closed)
{
    public double Ratio => Divide(Opened.Total, Closed.Total);

    public double RatioBefore => Divide(Opened.TotalBefore, Closed.TotalBefore);

    public static OpenedAndClosed Count(IEnumerable<Issue> items, DateTimeOffset now) => new(new(items.Opened(), now), new(items.Closed(), now));

    private static double Divide(int opened, int closed) => closed == 0 ? 0 : ((double)opened / closed).RoundToHundredth();
}
