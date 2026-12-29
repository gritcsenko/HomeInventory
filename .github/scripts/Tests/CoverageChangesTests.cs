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
        var before = Report(89.7, 73.9);
        var after = Report(89.6, 75);

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Should().Equal(
            "## Coverage changes",
            "",
            "Compared with abc.",
            "",
            "| Assembly | Lines | Branches |",
            "|:---|---:|---:|",
            "| **Total** | 89.6% (-0.1) | 75% (+1.1) |");
    }

    [Fact]
    public void Describe_Should_ShowUnchangedTotal()
    {
        var report = Report(89.6, 75);

        var actual = new CoverageChanges(report, report).Describe("abc");

        actual.Last().Should().Be("| **Total** | 89.6% (±0) | 75% (±0) |");
    }

    [Fact]
    public void Describe_Should_ShowOnlyChangedAssembliesByName()
    {
        var before = Report(80, 70, new("Same", 80, 70), new("Up", 50, 60), new("Down", 50, 60));
        var after = Report(80, 70, new("Same", 80, 70), new("Up", 55.5, 60), new("Down", 50, 59));

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Skip(7).Should().Equal(
            "| Down | 50% (±0) | 59% (-1) |",
            "| Up | 55.5% (+5.5) | 60% (±0) |");
    }

    [Fact]
    public void Describe_Should_ShowNewAssembly()
    {
        var before = Report(80, 70);
        var after = Report(80, 70, new AssemblyCoverage("New", 100, null));

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Last().Should().Be("| New | 100% (new) | – |");
    }

    [Fact]
    public void Describe_Should_ShowRemovedAssembly()
    {
        var before = Report(80, 70, new AssemblyCoverage("Gone", 10, null));
        var after = Report(80, 70);

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Last().Should().Be("| Gone | removed | – |");
    }

    [Fact]
    public void Parse_Should_ReadReportOfReportGenerator()
    {
        const string json = """{"summary":{"linecoverage":89.6,"branchcoverage":73.9},"coverage":{"assemblies":[{"name":"Core","coverage":95.9,"branchcoverage":null}]}}""";

        var actual = JsonSerializer.Deserialize(json, ReportGeneratorJson.Default.CoverageReport);

        actual.Should().BeEquivalentTo(Report(89.6, 73.9, new AssemblyCoverage("Core", 95.9, null)));
    }

    private static CoverageReport Report(double lines, double? branches, params AssemblyCoverage[] assemblies) =>
        new(new(lines, branches), new(assemblies));
}
