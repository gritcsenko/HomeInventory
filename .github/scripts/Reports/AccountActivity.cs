namespace HomeInventory.Scripts.Reports;

/// <summary>What an account did in the last 3 months. An account without merged pull requests has no time to merge.</summary>
/// <param name="Committer">The account and its commits.</param>
/// <param name="Contributions">The contributions by day.</param>
/// <param name="TimeToMerge">The median time to merge a pull request of the account.</param>
public sealed record AccountActivity(Committer Committer, ContributionCalendar Contributions, TimeSpan? TimeToMerge);
