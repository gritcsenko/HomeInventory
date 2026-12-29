using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class CoverageOverviewTests
{
    private static readonly CoverageSummary _summary = new(
        new(2026, 12, 29, 9, 5, 7, TimeSpan.Zero),
        "Cobertura",
        Assemblies: 2,
        Classes: 3,
        Files: 4,
        CoveredLines: 90,
        UncoveredLines: 10,
        CoverableLines: 100,
        TotalLines: 200,
        LineCoverage: 90,
        CoveredBranches: 3,
        TotalBranches: 4,
        BranchCoverage: 75,
        CoveredMethods: 7,
        TotalMethods: 8,
        MethodCoverage: 87.5);

    [Fact]
    public void Describe_Should_ShowSummary()
    {
        var sut = new CoverageOverview(new(_summary, new([])));

        var actual = sut.Describe();

        actual.Should().Equal(
            "# Summary",
            "<details open><summary>Summary</summary>",
            "",
            "|||",
            "|:---|:---|",
            "| Generated on: | 12/29/2026 - 09:05:07 |",
            "| Parser: | Cobertura |",
            "| Assemblies: | 2 |",
            "| Classes: | 3 |",
            "| Files: | 4 |",
            "| **Line coverage:** | 90% (90 of 100) |",
            "| Covered lines: | 90 |",
            "| Uncovered lines: | 10 |",
            "| Coverable lines: | 100 |",
            "| Total lines: | 200 |",
            "| **Branch coverage:** | 75% (3 of 4) |",
            "| Covered branches: | 3 |",
            "| Total branches: | 4 |",
            "| **Method coverage:** | 87.5% (7 of 8) |",
            "| Covered methods: | 7 |",
            "| Total methods: | 8 |",
            "",
            "</details>",
            "",
            "## Coverage");
    }

    [Fact]
    public void Describe_Should_ShowClassesOfEachAssembly()
    {
        var sut = new CoverageOverview(new(_summary, new(
        [
            new("Core", 95.9, 80, 97.1, [new("Core.Error", 100, null, 100), new("Core.Scope`1", 90, 80, 50)]),
            new("Web", 80, null, 70, [new("Web.Module", 80, null, 70)]),
        ])));

        var actual = sut.Describe();

        actual.SkipWhile(static line => line != "## Coverage").Skip(1).Should().Equal(
            "<details><summary>Core - 95.9%</summary>",
            "",
            "|**Name**|**Line**|**Branch**|**Method**|",
            "|:---|---:|---:|---:|",
            "|**Core**|**95.9%**|**80%**|**97.1%**|",
            "|Core.Error|100%||100%|",
            "|Core.Scope`1|90%|80%|50%|",
            "",
            "</details>",
            "<details><summary>Web - 80%</summary>",
            "",
            "|**Name**|**Line**|**Branch**|**Method**|",
            "|:---|---:|---:|---:|",
            "|**Web**|**80%**||**70%**|",
            "|Web.Module|80%||70%|",
            "",
            "</details>");
    }

    [Fact]
    public void Describe_Should_BreakLongNames()
    {
        var name = new string('a', 76);
        var sut = new CoverageOverview(new(_summary, new([new("Core", 100, null, 100, [new(name, 100, null, 100)])])));

        var actual = sut.Describe();

        actual.Should().Contain($"|{name[..75]}<br/>a|100%||100%|");
    }
}
