namespace HomeInventory.Scripts.Reports;

public sealed record OpenedAndClosed(MonthlyActivity Opened, MonthlyActivity Closed)
{
    public OpenedAndClosed(IReadOnlyCollection<Issue> items, DateTimeOffset now)
        : this(new MonthlyActivity(items.Opened(), now), new MonthlyActivity(items.Closed(), now))
    {
    }

    public Comparison Ratio => new(Divide(Opened.Comparison.Current, Closed.Comparison.Current), Divide(Opened.Comparison.Before, Closed.Comparison.Before));

    private static double Divide(double opened, double closed) => closed == 0 ? 0 : (opened / closed).RoundTo(100);
}
