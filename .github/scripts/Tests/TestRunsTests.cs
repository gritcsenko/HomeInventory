using System.Xml.Linq;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class TestRunsTests
{
    [Fact]
    public void FindFlaky_Should_FindTestThatFailedAndPassed()
    {
        var sut = new TestRuns([Run("1", new("Flaky", "Failed"), new("Good", "Passed")), Run("2", new("Flaky", "Passed"), new("Good", "Passed"))]);

        var actual = sut.FindFlaky();

        actual.Should().Equal("Flaky");
    }

    [Fact]
    public void FindFlaky_Should_IgnoreTestThatNeverPassed()
    {
        var sut = new TestRuns([Run("1", new TestOutcome("Broken", "Failed")), Run("2", new TestOutcome("Broken", "Failed"))]);

        var actual = sut.FindFlaky();

        actual.Should().BeEmpty();
    }

    [Fact]
    public void FindFlaky_Should_IgnoreSkippedRun()
    {
        var sut = new TestRuns([Run("1", new TestOutcome("Broken", "Failed")), Run("2", new TestOutcome("Broken", "NotExecuted"))]);

        var actual = sut.FindFlaky();

        actual.Should().BeEmpty();
    }

    [Fact]
    public void Describe_Should_ShowFailedTestsByName()
    {
        var sut = new TestRuns([Run("seed-1", new("Flaky", "Failed"), new("Broken", "Failed"), new("Good", "Passed")), Run("seed-2", new("Flaky", "Passed"), new("Broken", "Failed"), new("Good", "Passed"))]);

        var actual = sut.Describe();

        actual.Should().Equal(
            "## Repeated tests",
            "",
            "| Test | Result | Failed in |",
            "|:---|:---|:---|",
            "| Broken | Always fails | seed-1, seed-2 |",
            "| Flaky | Flaky | seed-1 |");
    }

    [Fact]
    public void Describe_Should_EscapeTestName()
    {
        var sut = new TestRuns([Run("1", new TestOutcome("Parse(text: \"a|b\")", "Failed"))]);

        var actual = sut.Describe();

        actual.Last().Should().Be("| Parse(text: \"a\\|b\") | Always fails | 1 |");
    }

    [Fact]
    public void Describe_Should_TellThatNothingFailed()
    {
        var sut = new TestRuns([Run("1", new TestOutcome("Good", "Passed")), Run("2", new TestOutcome("Good", "Passed"))]);

        var actual = sut.Describe();

        actual.Should().Equal("## Repeated tests", "", "No test failed. Runs: 2.");
    }

    [Fact]
    public void Parse_Should_ReadAllReports()
    {
        var report = XElement.Parse("""
            <TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
              <Results>
                <UnitTestResult testName="First" outcome="Passed" />
                <UnitTestResult testName="Second" outcome="Failed"><Output /></UnitTestResult>
              </Results>
            </TestRun>
            """);
        var other = XElement.Parse("""<TestRun><Results><UnitTestResult testName="Third" outcome="NotExecuted" /></Results></TestRun>""");

        var actual = TestRun.Parse("seed-1", [report, other]);

        actual.Should().BeEquivalentTo(Run("seed-1", new("First", "Passed"), new("Second", "Failed"), new("Third", "NotExecuted")));
    }

    [Fact]
    public void Parse_Should_RejectRunWithoutResults()
    {
        var report = XElement.Parse("<TestRun><Results /></TestRun>");

        var actual = () => TestRun.Parse("seed-1", [report]);

        actual.Should().Throw<InvalidDataException>().WithMessage("*seed-1*");
    }

    private static TestRun Run(string name, params TestOutcome[] outcomes) => new(name, outcomes);
}
