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
            "## ❌ Build failed",
            "",
            "### 🔎 [Unit tests](https://example.com/job/1)",
            "",
            "Failed step: Check formatting",
            "",
            "<details open><summary>End of the log</summary>",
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

        actual.Skip(4).Take(6).Should().Equal("Failed step: Test", "", "<details open><summary>End of the log</summary>", "", "```text", "line 2");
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

    [Fact]
    public void Describe_Should_ShowFailedTestsWithMessageAndLocation()
    {
        var log = new JobLog([
            "2026-12-29T10:00:01.0000000Z Running tests",
            "2026-12-29T10:00:01.0000000Z failed Tests.Sum Should Add (1s 24ms)",
            "2026-12-29T10:00:01.0000000Z   from /home/runner/Tests.dll (net11.0|x64)",
            "2026-12-29T10:00:01.0000000Z   Expected 3.",
            "2026-12-29T10:00:01.0000000Z     at Assertions.Throw(String message)",
            "2026-12-29T10:00:01.0000000Z     at Tests.Sum_Should_Add() in /_/src/Tests.cs:9",
            "2026-12-29T10:00:01.0000000Z     at System.Reflection.Invoke()",
            "2026-12-29T10:00:01.0000000Z Test run summary: Failed!",
            "2026-12-29T10:00:01.0000000Z   failed: 1",
        ]);
        var sut = new FailureReport("Build", [new(Job(Step("Test", "failure")), [new(".github", 1, "failure", "Tests failed.")], log)]);

        var actual = sut.Describe();

        actual.Skip(3).Should().Equal(
            "",
            "```text",
            "failed Tests.Sum Should Add (1s 24ms)",
            "  Expected 3.",
            "    at Tests.Sum_Should_Add() in /_/src/Tests.cs:9",
            "Tests failed.",
            "```",
            "",
            "Failed step: Test");
    }

    [Fact]
    public void Describe_Should_ShowSameErrorOnce()
    {
        var error = new Annotation("src/Error.cs", 9, "failure", "Insert '\\s'.");
        var sut = new FailureReport("Build", [new(Job(), [error, error], new([]))]);

        var actual = sut.Describe();

        actual.Skip(4).Should().Equal("```text", "src/Error.cs:9: Insert '\\s'.", "```");
    }

    [Fact]
    public void Describe_Should_LimitErrors()
    {
        var annotations = Enumerable.Range(1, 32).Select(static number => new Annotation("src/Error.cs", number, "failure", "Wrong.")).ToArray();
        var sut = new FailureReport("Build", [new(Job(), annotations, new([]))]);

        var actual = sut.Describe();

        actual.TakeLast(3).Should().Equal("src/Error.cs:30: Wrong.", "… and 2 more", "```");
    }

    [Fact]
    public void Describe_Should_KeepLongErrorOfCompiler()
    {
        var message = new string('x', 201);
        var sut = new FailureReport("Build", [new(Job(), [new(".github", 1, "failure", message)], new([]))]);

        var actual = sut.Describe();

        actual.Should().Contain(message);
    }

    [Fact]
    public void Describe_Should_LeaveOutDetailsThatDoNotFitInComment()
    {
        var log = new JobLog(Enumerable.Repeat($"2026-12-29T10:00:01.0000000Z {new string('x', 200)}", 40));
        var job = new FailedJob(Job(Step("Test", "failure")), [new(".github", 1, "failure", "Wrong.")], log);
        var sut = new FailureReport("Build", Enumerable.Repeat(job, 9));

        var actual = sut.Describe().ToArray();

        actual.Should().Contain("Wrong.").And.Contain("Failed step: Test").And.NotContain("<details open><summary>End of the log</summary>");
        actual.Should().Contain("The details are too long for a comment. Follow the links of the jobs to read them.");
    }

    [Fact]
    public void Describe_Should_LeaveOutLogOfStepWithMarkedError()
    {
        var log = new JobLog([
            "2026-12-29T10:00:01.0000000Z ##[error]/home/src/Error.cs(9,1): error WHITESPACE: Insert '\\s'.",
            "2026-12-29T10:00:01.0000000Z Running analyzers",
            "2026-12-29T10:00:01.0000000Z ##[error]Process completed with exit code 1.",
        ]);
        var sut = new FailureReport("Build", [new(Job(Step("Format", "failure")), [new("src/Error.cs", 9, "failure", "Insert '\\s'.")], log)]);

        var actual = sut.Describe();

        actual.Last().Should().Be("Failed step: Format");
    }

    [Fact]
    public void Describe_Should_ShowEndOfLogWhenOnlyExitCodeIsMarked()
    {
        var log = new JobLog(["2026-12-29T10:00:01.0000000Z the cause", "2026-12-29T10:00:01.0000000Z ##[error]Process completed with exit code 1."]);
        var sut = new FailureReport("Build", [new(Job(Step("Check", "failure")), [], log)]);

        var actual = sut.Describe();

        actual.Should().Contain("the cause");
    }

    private static WorkflowJob Job(params JobStep[] steps) => new(1, "Unit tests", new("https://example.com/job/1"), steps);

    private static JobStep Step(string name, string conclusion) => new(name, conclusion, _time, _time.AddSeconds(2));
}
