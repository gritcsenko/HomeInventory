namespace HomeInventory.Scripts.Reports;

public sealed record RepositoryEvent(Account Actor, string ActivityType, DateTimeOffset Timestamp)
{
    public bool IsPush => ActivityType is "push" or "force_push" or "pr_merge" or "merge_queue_merge";
}
