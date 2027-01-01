using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class ChangedLinesCoverageTests
{
    [Fact]
    public async Task DescribeAsync_Should_TellWhenNoChangedLineIsMeasured()
    {
        string[] diff = ["+++ b/src/A.cs", "@@ -1 +1 @@"];

        var actual = await DescribeAsync(diff, []);

        actual.Should().Equal("## Changed lines", "", "No changed lines are measured by the unit tests.");
    }

    [Fact]
    public async Task DescribeAsync_Should_CountCoveredLines()
    {
        string[] diff = ["+++ b/src/A.cs", "@@ -1,2 +1,2 @@", "@@ -5 +5 @@ class A"];
        string[] lcov = ["SF:/repo/src/A.cs", "DA:1,1", "DA:2,3", "DA:3,1", "DA:5,1"];

        var actual = await DescribeAsync(diff, lcov);

        actual.Should().Equal("## Changed lines", "", "3 of 3 changed lines are covered (100%).");
    }

    [Fact]
    public async Task DescribeAsync_Should_ListLinesThatAreNotCovered()
    {
        string[] diff = ["+++ b/src/A.cs", "@@ -1,3 +1,3 @@"];
        string[] lcov = ["SF:/repo/src/A.cs", "DA:1,1", "DA:2,0", "DA:3,1"];

        var actual = await DescribeAsync(diff, lcov);

        actual.Skip(2).Should().Equal(
            "2 of 3 changed lines are covered (66.6%).",
            "",
            "| File | Lines not covered |",
            "|:---|:---|",
            "| src/A.cs | 2 |");
    }

    [Fact]
    public async Task DescribeAsync_Should_ListLinesAsRangesForEachFile()
    {
        string[] diff = ["+++ b/src/B.cs", "@@ -1 +1 @@", "+++ b/src/A.cs", "@@ -3 +3 @@", "@@ -6,3 +6,3 @@"];
        string[] lcov = ["SF:/repo/src/A.cs", "DA:3,0", "DA:6,0", "DA:7,0", "DA:8,0", "SF:/repo/src/B.cs", "DA:1,0"];

        var actual = await DescribeAsync(diff, lcov);

        actual.Skip(6).Should().Equal("| src/A.cs | 3, 6–8 |", "| src/B.cs | 1 |");
    }

    [Fact]
    public async Task DescribeAsync_Should_FindFileWithSpaceInName()
    {
        string[] diff = ["+++ b/src/New file.cs\t", "@@ -0,0 +1 @@"];
        string[] lcov = ["SF:/repo/src/New file.cs", "DA:1,1"];

        var actual = await DescribeAsync(diff, lcov);

        actual.Last().Should().StartWith("1 of 1 ");
    }

    [Fact]
    public async Task DescribeAsync_Should_IgnoreDeletedLines()
    {
        string[] diff = ["+++ b/src/A.cs", "@@ -2 +1,0 @@"];
        string[] lcov = ["SF:/repo/src/A.cs", "DA:1,1"];

        var actual = await DescribeAsync(diff, lcov);

        actual.Last().Should().StartWith("No changed lines ");
    }

    private static async Task<IEnumerable<string>> DescribeAsync(IEnumerable<string> diff, IEnumerable<string> lcov)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var report = await LcovReport.ReadAsync(lcov.ToAsyncEnumerable(), "/repo/", cancellationToken);
        return await new ChangedLinesCoverage(new(diff.ToAsyncEnumerable()), report).DescribeAsync(cancellationToken);
    }
}
