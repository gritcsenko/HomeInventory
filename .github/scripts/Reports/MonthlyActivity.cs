namespace HomeInventory.Scripts.Reports;

/// <summary>Counts of contributions for each of the last 30 days, oldest first, and their totals compared with the 30 days before.</summary>
public sealed class MonthlyActivity
{
    public const int Days = 30;

    private readonly int[] _people = new int[Days];
    private readonly int[] _bots = new int[Days];
    private readonly int[] _all = new int[Days];
    private readonly int _peopleBefore;
    private readonly int _botsBefore;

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
                case < 2 * Days when user.IsBot:
                    _botsBefore++;
                    break;
                case < 2 * Days:
                    _peopleBefore++;
                    break;
            }
        }
    }

    public IReadOnlyCollection<int> People => _people;

    public IReadOnlyCollection<int> Bots => _bots;

    public IReadOnlyCollection<int> All => _all;

    public Comparison PeopleComparison => new(_people.Sum(), _peopleBefore);

    public Comparison BotsComparison => new(_bots.Sum(), _botsBefore);

    public Comparison Comparison => new(_all.Sum(), _peopleBefore + _botsBefore);
}
