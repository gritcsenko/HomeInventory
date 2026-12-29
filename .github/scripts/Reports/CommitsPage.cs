using System.Text.Json.Serialization;

namespace HomeInventory.Scripts.Reports;

/// <summary>A page of the response to commits.graphql.</summary>
public sealed record CommitsPage(CommitsData Data)
{
    [JsonIgnore]
    public IReadOnlyCollection<Commit> Commits => Data.Repository.DefaultBranchRef.Target.History.Nodes;
}

public sealed record CommitsData(CommitsRepository Repository);

public sealed record CommitsRepository(CommitsBranch DefaultBranchRef);

public sealed record CommitsBranch(CommitsTarget Target);

public sealed record CommitsTarget(CommitsHistory History);

public sealed record CommitsHistory(IReadOnlyCollection<Commit> Nodes);
