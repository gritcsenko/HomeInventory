using System.Text.Json;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class JsonFileExtensionsTests : IDisposable
{
    private readonly string _path = Path.GetTempFileName();

    public void Dispose() => File.Delete(_path);

    [Fact]
    public async Task ReadFileAsync_Should_ReturnContentOfFile()
    {
        await File.WriteAllTextAsync(_path, """{"workflow_runs":[]}""", TestContext.Current.CancellationToken);

        var actual = await GitHubJson.Default.WorkflowRunsPage.ReadFileAsync(_path, TestContext.Current.CancellationToken);

        actual.WorkflowRuns.Should().BeEmpty();
    }

    [Fact]
    public async Task ReadFileAsync_Should_Throw_When_FileContainsNull()
    {
        await File.WriteAllTextAsync(_path, "null", TestContext.Current.CancellationToken);

        var actual = () => GitHubJson.Default.WorkflowRunsPage.ReadFileAsync(_path, TestContext.Current.CancellationToken);

        await actual.Should().ThrowAsync<JsonException>().WithMessage($"*{_path}*");
    }
}
