namespace HomeInventory.Scripts.Reports;

/// <summary>The contributions of the last 3 months by day, in UTC. The clock of GitHub can be ahead, so later contributions count as today.</summary>
public sealed class ContributionCalendar
{
    public const int Months = 3;

    /// <summary>The number of weeks that 3 months can touch.</summary>
    public const int MaxWeeks = 14;

    public const int DaysPerWeek = 7;

    public ContributionCalendar(IEnumerable<Contribution> contributions, DateTimeOffset now)
    {
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var firstDay = GetFirstDay(today);
        var usersByDay = contributions.ToLookup(contribution => GetDay(contribution.Time), static contribution => contribution.User);

        Days =
        [
            .. Enumerable.Range(0, today.DayNumber - firstDay.DayNumber + 1)
                .Select(firstDay.AddDays)
                .Select((day, index) => new ContributionDay(day, ((int)firstDay.DayOfWeek + index) / DaysPerWeek, CountByAccount(usersByDay[day]))),
        ];

        DateOnly GetDay(DateTimeOffset time)
        {
            var day = DateOnly.FromDateTime(time.UtcDateTime);
            return day > today ? today : day;
        }
    }

    public IReadOnlyCollection<ContributionDay> Days { get; }

    public int Total => Days.Sum(static day => day.Count);

    public static DateOnly GetFirstDay(DateOnly today) => today.AddMonths(-Months).AddDays(1);

    public bool Includes(DateTimeOffset time) => DateOnly.FromDateTime(time.UtcDateTime) >= Days.First().Date;

    /// <summary>Finds the first Sunday of each month, because Sundays are in the top row. Leaves out a month that has too few weeks for its name.</summary>
    public IEnumerable<ContributionDay> FindMonthsToName()
    {
        const int weeksPerName = 3;
        var months = Days.Where(static day => day.Date.DayOfWeek == DayOfWeek.Sunday).DistinctBy(static day => day.Date.Month).AsReadOnly();
        return months
            .Zip(months.Skip(1).Select(static next => next.Week).Append(int.MaxValue))
            .Where(static month => month.Second - month.First.Week >= weeksPerName)
            .Select(static month => month.First);
    }

    /// <summary>Finds the first day of each month that has days of another month before it.</summary>
    public IEnumerable<ContributionDay> FindStartsOfMonths() => Days.Skip(1).Where(static day => day.Date.Day == 1);

    private static IReadOnlyCollection<AccountContributions> CountByAccount(IEnumerable<Account> users) =>
    [
        .. users
            .GroupBy(static user => user)
            .OrderBy(static contributions => contributions.Key.IsBot)
            .ThenBy(static contributions => contributions.Key.Login, StringComparer.Ordinal)
            .Select(static contributions => new AccountContributions(contributions.Key.Login, contributions.Count())),
    ];
}
