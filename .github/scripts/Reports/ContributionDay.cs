namespace HomeInventory.Scripts.Reports;

/// <summary>A day of the contribution calendar.</summary>
/// <param name="Date">The date in UTC.</param>
/// <param name="Week">The number of the week, starting with 0. Weeks start on Sunday, as on GitHub.</param>
/// <param name="Accounts">The contributions of each account. The order does not depend on their number.</param>
public sealed record ContributionDay(DateOnly Date, int Week, IReadOnlyCollection<AccountContributions> Accounts)
{
    public int Count => Accounts.Sum(static account => account.Count);
}
