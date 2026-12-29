using System.Text.Json.Serialization;

namespace HomeInventory.Scripts.Reports;

/// <summary>A page of the response to commits.graphql.</summary>
public sealed record CommitsPage(CommitsData Data)
{
    [JsonIgnore]
    public IReadOnlyCollection<Commit> Commits => Data.Repository.DefaultBranchRef.Target.History.Nodes;
}
