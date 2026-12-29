namespace HomeInventory.Scripts.Reports;

/// <summary>An author with the number of their commits. An author that is unknown to GitHub has no avatar.</summary>
public sealed record Committer(string Login, Uri? AvatarUrl, int Commits);
