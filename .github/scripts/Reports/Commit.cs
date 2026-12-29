namespace HomeInventory.Scripts.Reports;

/// <summary>A commit as commits.graphql returns it.</summary>
public sealed record Commit(DateTimeOffset CommittedDate, CommitParents Parents, CommitAuthors Authors)
{
    public bool IsMerge => Parents.TotalCount > 1;
}
