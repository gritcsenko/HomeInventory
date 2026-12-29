using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class CoverageArtifactsTests
{
    private static readonly DateTimeOffset _time = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Find_Should_ReturnReportOfCommit()
    {
        Artifact[] artifacts = [new(1, Expired: false, _time, new("main", "abc", 10, 10))];

        var actual = new CoverageArtifacts(artifacts).Find(["abc"]);

        actual.Should().Equal(new CoverageArtifact(1, "abc", _time));
    }

    [Fact]
    public void Find_Should_ReturnReportsInOrderOfCommits()
    {
        Artifact[] artifacts = [new(1, Expired: false, _time, new("main", "old", 10, 10)), new(2, Expired: false, _time, new("main", "new", 10, 10))];

        var actual = new CoverageArtifacts(artifacts).Find(["new", "without report", "old"]);

        actual.Select(static a => a.Id).Should().Equal(2, 1);
    }

    [Fact]
    public void Find_Should_SkipExpiredReport()
    {
        Artifact[] artifacts = [new(1, Expired: true, _time, new("main", "abc", 10, 10))];

        var actual = new CoverageArtifacts(artifacts).Find(["abc"]);

        actual.Should().BeEmpty();
    }

    [Theory]
    [InlineData("feature", 10)]
    [InlineData("main", 20)]
    public void Find_Should_SkipReportOfOtherBranchOrFork(string branch, long headRepositoryId)
    {
        Artifact[] artifacts = [new(1, Expired: false, _time, new(branch, "abc", 10, headRepositoryId))];

        var actual = new CoverageArtifacts(artifacts).Find(["abc"]);

        actual.Should().BeEmpty();
    }

    [Fact]
    public void Find_Should_ReturnFirstReportOfCommit()
    {
        Artifact[] artifacts =
        [
            new(1, Expired: false, _time.AddDays(1), new("main", "abc", 10, 10)),
            new(2, Expired: false, _time, new("main", "abc", 10, 10)),
        ];

        var actual = new CoverageArtifacts(artifacts).Find(["abc"]);

        actual.Select(static a => a.Id).Should().Equal(2);
    }

    [Fact]
    public void ToString_Should_ReturnFieldsForShell()
    {
        var sut = new CoverageArtifact(1, "abc", _time);

        var actual = sut.ToString();

        actual.Should().Be("1 abc 2026-12-29T10:00:00Z");
    }
}
