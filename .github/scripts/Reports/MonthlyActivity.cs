namespace HomeInventory.Scripts.Reports;

/// <summary>Counts of contributions for each of the last 30 days, oldest first, and their total compared with the 30 days before.</summary>
public sealed class MonthlyActivity
{
    public const int Days = 30;

    private readonly int[] _people = new int[Days];
    private readonly int[] _bots = new int[Days];
    private readonly int[] _all = new int[Days];
    private readonly int _totalBefore;

    public MonthlyActivity(IEnumerable<Contribution> contributions, DateTimeOffset now)
    {
        foreach (var (user, time) in contributions)
        {
            var age = (now - time).Days;
            switch (age)
            {
                case < Days:
                    {
                        var day = Days - 1 - age;
                        (user.IsBot ? _bots : _people)[day]++;
                        _all[day]++;
                        break;
                    }
                case < 2 * Days:
                    _totalBefore++;
                    break;
            }
        }
    }

    public IReadOnlyCollection<int> People => _people;

    public IReadOnlyCollection<int> Bots => _bots;

    public IReadOnlyCollection<int> All => _all;

    public int Total => _all.Sum();

    public Comparison Comparison => new(Total, _totalBefore);
}
