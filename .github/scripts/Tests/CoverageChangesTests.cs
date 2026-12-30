using System.Text.Json;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class CoverageChangesTests
{
    [Fact]
    public void Describe_Should_ShowTotalWithChange()
    {
        var before = Report(89.7, 73.9, 88.2);
        var after = Report(89.6, 75, 88);

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Should().Equal(
            "## Coverage changes",
            "",
            "Compared with abc.",
            "",
            "| Assembly | Lines | Branches | Methods |",
            "|:---|---:|---:|---:|",
            "| **Total** | 89.6% (-0.1) | 75% (+1.1) | 88% (-0.2) |");
    }

    [Fact]
    public void Describe_Should_ShowUnchangedTotal()
    {
        var report = Report(89.6, 75, 88);

        var actual = new CoverageChanges(report, report).Describe("abc");

        actual.Last().Should().Be("| **Total** | 89.6% (±0) | 75% (±0) | 88% (±0) |");
    }

    [Fact]
    public void Describe_Should_ShowOnlyChangedAssembliesByName()
    {
        var before = Report(80, 70, 90, new("Same", 80, 70, 90, [new("Same.Class", 80, 70, 90)]), new("Up", 50, 60, 70, []), new("Down", 50, 60, 70, []));
        var after = Report(80, 70, 90, new("Same", 80, 70, 90, [new("Same.Class", 80, 70, 90)]), new("Up", 55.5, 60, 70, []), new("Down", 50, 59, 68.5, []));

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Skip(7).Should().Equal(
            "| Down | 50% (±0) | 59% (-1) | 68.5% (-1.5) |",
            "| Up | 55.5% (+5.5) | 60% (±0) | 70% (±0) |");
    }

    [Fact]
    public void Describe_Should_ShowNewAssembly()
    {
        var before = Report(80, 70, 90);
        var after = Report(80, 70, 90, new AssemblyCoverage("New", 100, null, 100, []));

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Last().Should().Be("| New | 100% (new) | – | 100% (new) |");
    }

    [Fact]
    public void Describe_Should_ShowRemovedAssembly()
    {
        var before = Report(80, 70, 90, new AssemblyCoverage("Gone", 10, null, 20, []));
        var after = Report(80, 70, 90);

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Last().Should().Be("| Gone | removed | – | removed |");
    }

    [Fact]
    public void FindDrops_Should_FindDropOfLinesThatRoundingHides()
    {
        var before = CountsReport(lines: new(2000, 2100), branches: new(8, 10), methods: new(9, 10));
        var after = CountsReport(lines: new(2000, 2101), branches: new(8, 10), methods: new(9, 10));

        var actual = new CoverageChanges(before, after).FindDrops();

        actual.Should().Equal("Line coverage is lower than in main: 2000 of 2101 instead of 2000 of 2100.");
    }

    [Fact]
    public void FindDrops_Should_FindDropOfBranchesAndMethods()
    {
        var before = CountsReport(lines: new(9, 10), branches: new(8, 10), methods: new(9, 10));
        var after = CountsReport(lines: new(9, 10), branches: new(7, 10), methods: new(8, 9));

        var actual = new CoverageChanges(before, after).FindDrops();

        actual.Should().Equal(
            "Branch coverage is lower than in main: 7 of 10 instead of 8 of 10.",
            "Method coverage is lower than in main: 8 of 9 instead of 9 of 10.");
    }

    [Fact]
    public void FindDrops_Should_FindNothingWhenCoverageIsSameOrHigher()
    {
        var before = CountsReport(lines: new(9, 10), branches: new(8, 10), methods: new(9, 10));
        var after = CountsReport(lines: new(18, 20), branches: new(9, 10), methods: new(10, 11));

        var actual = new CoverageChanges(before, after).FindDrops();

        actual.Should().BeEmpty();
    }

    [Fact]
    public void FindDrops_Should_FindNothingWhenThereIsNothingToCover()
    {
        var before = CountsReport(lines: new(9, 10), branches: new(8, 10), methods: new(0, 0));
        var after = CountsReport(lines: new(9, 10), branches: new(0, 0), methods: new(1, 2));

        var actual = new CoverageChanges(before, after).FindDrops();

        actual.Should().BeEmpty();
    }

    [Fact]
    public void Parse_Should_ReadReportOfReportGenerator()
    {
        const string json = """
            {
              "summary": {
                "generatedon": "2026-12-29T09:05:07Z", "parser": "Cobertura", "assemblies": 1, "classes": 2, "files": 3,
                "coveredlines": 4, "uncoveredlines": 5, "coverablelines": 9, "totallines": 10, "linecoverage": 44.4,
                "coveredbranches": 6, "totalbranches": 7, "branchcoverage": 85.7,
                "coveredmethods": 8, "totalmethods": 11, "methodcoverage": 72.7
              },
              "coverage": {
                "assemblies": [
                  {
                    "name": "Core", "coverage": 95.9, "branchcoverage": null, "methodcoverage": 97.1,
                    "classesinassembly": [{ "name": "Core.Error", "coverage": 100, "branchcoverage": null, "methodcoverage": 90 }]
                  }
                ]
              }
            }
            """;

        var actual = JsonSerializer.Deserialize(json, ReportGeneratorJson.Default.CoverageReport);

        actual.Should().BeEquivalentTo(new CoverageReport(
            new(new(2026, 12, 29, 9, 5, 7, TimeSpan.Zero), "Cobertura", 1, 2, 3, 4, 5, 9, 10, 44.4, 6, 7, 85.7, 8, 11, 72.7),
            new([new("Core", 95.9, null, 97.1, [new("Core.Error", 100, null, 90)])])));
    }

    private static CoverageReport Report(double lines, double? branches, double? methods, params AssemblyCoverage[] assemblies) =>
        new(new(default, "Cobertura", 0, 0, 0, 0, 0, 0, 0, lines, 0, 0, branches, 0, 0, methods), new(assemblies));

    private static CoverageReport CountsReport(CoverageCount lines, CoverageCount branches, CoverageCount methods) =>
        new(new(default, "Cobertura", 0, 0, 0, lines.Covered, 0, lines.Total, 0, 0, branches.Covered, branches.Total, 0, methods.Covered, methods.Total, 0), new([]));
}
