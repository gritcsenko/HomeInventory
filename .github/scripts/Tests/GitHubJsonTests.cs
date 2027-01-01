using System.Text.Json;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class GitHubJsonTests
{
    private static readonly DateTimeOffset _time = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void WorkflowRunsPage_Should_ReadResponse()
    {
        const string json = """{"workflow_runs":[{"run_number":7,"conclusion":"success","run_started_at":"2026-12-29T10:00:00Z","updated_at":"2026-12-29T10:01:00Z"}]}""";

        var actual = JsonSerializer.Deserialize(json, GitHubJson.Default.WorkflowRunsPage);

        actual.Should().BeOfType<WorkflowRunsPage>().Which.WorkflowRuns.Should().Equal(new WorkflowRun(7, "success", _time, _time.AddMinutes(1)));
    }

    [Fact]
    public void ArtifactsPage_Should_ReadPages()
    {
        const string json = """[{"artifacts":[{"id":1,"expired":false,"created_at":"2026-12-29T10:00:00Z","workflow_run":{"head_branch":"main","head_sha":"abc","repository_id":10,"head_repository_id":20}}]}]""";

        var actual = JsonSerializer.Deserialize(json, GitHubJson.Default.ArtifactsPageArray);

        actual.Should().ContainSingle().Which.Artifacts.Should().Equal(new Artifact(1, Expired: false, _time, new("main", "abc", 10, 20)));
    }

    [Fact]
    public void Issues_Should_ReadPages()
    {
        const string json = """
            [[{"user":{"login":"ann","type":"User"},"created_at":"2026-12-29T10:00:00Z","closed_at":null,"labels":[{"name":"area | back end"}],"type":{"name":"Bug"}},
              {"user":{"login":"ann","type":"User"},"created_at":"2026-12-29T10:00:00Z","closed_at":"2026-12-29T10:00:00Z","labels":[],"type":null,"pull_request":{"merged_at":"2026-12-29T10:00:00Z"}}]]
            """;

        var actual = JsonSerializer.Deserialize(json, GitHubJson.Default.IssueArrayArray);

        actual.Should().ContainSingle().Which.Should().BeEquivalentTo(
        [
            new Issue(new("ann", "User"), _time, ClosedAt: null, [new("area | back end")], new("Bug")),
            new Issue(new("ann", "User"), _time, _time, Labels: [], Type: null, new(_time)),
        ]);
    }

    [Fact]
    public void RepositoryEvents_Should_ReadPages()
    {
        const string json = """[[{"actor":{"login":"ann","type":"User"},"activity_type":"push","timestamp":"2026-12-29T10:00:00Z"}]]""";

        var actual = JsonSerializer.Deserialize(json, GitHubJson.Default.RepositoryEventArrayArray);

        actual.Should().ContainSingle().Which.Should().Equal(new RepositoryEvent(new("ann", "User"), "push", _time));
    }

    [Fact]
    public void CommitsPage_Should_ReadPages()
    {
        const string json = """
            [{"data":{"repository":{"defaultBranchRef":{"target":{"history":{"nodes":[{"parents":{"totalCount":1},"committedDate":"2026-12-29T10:00:00Z",
              "authors":{"nodes":[{"name":"Ann","user":{"login":"ann","avatarUrl":"https://example.com/ann"}},{"name":"Bob","user":null}]}}]}}}}}}]
            """;

        var actual = JsonSerializer.Deserialize(json, GitHubGraphJson.Default.CommitsPageArray);

        actual.Should().ContainSingle().Which.Commits.Should().BeEquivalentTo(
            [new Commit(_time, new(1), new([new("Ann", new("ann", new("https://example.com/ann"))), new("Bob", User: null)]))]);
    }
}
