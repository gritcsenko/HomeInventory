namespace HomeInventory.Scripts.Reports;

/// <summary>Something that an account did a number of days ago.</summary>
public sealed record Contribution(Account User, int Age);

public static class ContributionExtensions
{
    extension(IEnumerable<Contribution> contributions)
    {
        public IReadOnlyCollection<Contribution> ThisMonth() => [.. contributions.Where(static c => c.Age < 30)];

        public IReadOnlyCollection<Contribution> MonthBefore() => [.. contributions.Where(static c => c.Age is >= 30 and < 60)];

        public IReadOnlyCollection<Contribution> People() => [.. contributions.Where(static c => !c.User.IsBot)];

        public IReadOnlyCollection<Contribution> Bots() => [.. contributions.Where(static c => c.User.IsBot)];

        /// <summary>Counts the contributions of each of the last 30 days, oldest first.</summary>
        public IReadOnlyList<int> PerDay() => [.. Enumerable.Range(0, 30).Select(day => contributions.Count(c => c.Age == 29 - day))];
    }
}
