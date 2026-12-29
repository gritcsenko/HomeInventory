namespace HomeInventory.Scripts.Reports;

/// <summary>A commit as commits.graphql returns it.</summary>
public sealed record Commit(DateTimeOffset CommittedDate, CommitParents Parents, CommitAuthors Authors)
{
    public bool IsMerge => Parents.TotalCount > 1;
}

public sealed record CommitParents(int TotalCount);

public sealed record CommitAuthors(IReadOnlyCollection<CommitAuthor> Nodes);

/// <summary>The author of a commit. An author whose email address is unknown to GitHub has no user.</summary>
public sealed record CommitAuthor(string Name, CommitUser? User)
{
    public string Login => User?.Login ?? Name;

    /// <summary>GitHub returns coding agents as users, not as bots.</summary>
    public bool IsCodingAgent => Login is "claude" or "Copilot";
}

public sealed record CommitUser(string Login, Uri AvatarUrl);
