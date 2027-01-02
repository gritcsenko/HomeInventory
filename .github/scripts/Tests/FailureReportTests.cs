using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class FailureReportTests
{
    private static readonly DateTimeOffset _time = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Describe_Should_ShowJobWithFailedStep()
    {
        var log = new JobLog(["2026-12-29T10:00:01.0000000Z output"]);
        var sut = new FailureReport("Build", [new(Job(Step("Checkout", "success"), Step("Check formatting", "failure")), [], log)]);

        var actual = sut.Describe();

        actual.Should().Equal(
            "## Build failed",
            "",
            "### [Unit tests](https://example.com/job/1)",
            "",
            "Failed step: Check formatting",
            "",
            "<details><summary>End of the log</summary>",
            "",
            "```text",
            "output",
            "```",
            "",
            "</details>");
    }

    [Fact]
    public void Describe_Should_ShowErrorsByFile()
    {
        var sut = new FailureReport("Build",
        [
            new(
                Job(),
                [
                    new(".github", 13, "failure", "Process completed with exit code 1."),
                    new("src/Result.cs", 16, "failure", "Insert '\\s'."),
                    new("src/Result.cs", 9, "failure", "List<T> is wrong."),
                    new("src/Error.cs", 20, "warning", "Not an error."),
                    new(".github", 12, "failure", "Line coverage is lower than in main."),
                ],
                new([])),
        ]);

        var actual = sut.Describe();

        actual.Skip(3).Should().Equal(
            "",
            "```text",
            "Line coverage is lower than in main.",
            "src/Result.cs:9: List<T> is wrong.",
            "src/Result.cs:16: Insert '\\s'.",
            "```");
    }

    [Fact]
    public void Describe_Should_ShowEndOfLogOfFailedStep()
    {
        var log = new JobLog(Enumerable.Range(1, 41).Select(static number => $"2026-12-29T10:00:01.0000000Z line {number}"));
        var sut = new FailureReport("Build", [new(Job(Step("Test", "failure")), [], log)]);

        var actual = sut.Describe().ToArray();

        actual.Skip(4).Take(6).Should().Equal("Failed step: Test", "", "<details><summary>End of the log</summary>", "", "```text", "line 2");
        actual.TakeLast(4).Should().Equal("line 41", "```", "", "</details>");
    }

    [Fact]
    public void Describe_Should_ShortenLongLinesOfLog()
    {
        var log = new JobLog([$"2026-12-29T10:00:01.0000000Z {new string('x', 201)}"]);
        var sut = new FailureReport("Build", [new(Job(Step("Test", "failure")), [], log)]);

        var actual = sut.Describe();

        actual.Should().Contain($"{new string('x', 200)}…");
    }

    [Fact]
    public void Describe_Should_KeepBackticksOfLogInCodeBlock()
    {
        var log = new JobLog(["2026-12-29T10:00:01.0000000Z ```", "2026-12-29T10:00:01.0000000Z @ann"]);
        var sut = new FailureReport("Build", [new(Job(Step("Test", "failure")), [], log)]);

        var actual = sut.Describe();

        actual.Skip(8).Take(4).Should().Equal("````text", "```", "@ann", "````");
    }

    private static WorkflowJob Job(params JobStep[] steps) => new(1, "Unit tests", new("https://example.com/job/1"), steps);

    private static JobStep Step(string name, string conclusion) => new(name, conclusion, _time, _time.AddSeconds(2));
}
