namespace HomeInventory.Scripts.Reports;

/// <summary>The author of a commit. An author whose email address is unknown to GitHub has no user.</summary>
public sealed record CommitAuthor(string Name, CommitUser? User)
{
    public string Login => User?.Login ?? Name;

    /// <summary>GitHub returns coding agents as users, not as bots.</summary>
    public bool IsCodingAgent => Login is "claude" or "Copilot";
}
