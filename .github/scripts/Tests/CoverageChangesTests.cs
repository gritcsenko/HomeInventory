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
        var before = Report(80, 70, 90, new("Same", 80, 70, 90), new("Up", 50, 60, 70), new("Down", 50, 60, 70));
        var after = Report(80, 70, 90, new("Same", 80, 70, 90), new("Up", 55.5, 60, 70), new("Down", 50, 59, 68.5));

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Skip(7).Should().Equal(
            "| Down | 50% (±0) | 59% (-1) | 68.5% (-1.5) |",
            "| Up | 55.5% (+5.5) | 60% (±0) | 70% (±0) |");
    }

    [Fact]
    public void Describe_Should_ShowNewAssembly()
    {
        var before = Report(80, 70, 90);
        var after = Report(80, 70, 90, new AssemblyCoverage("New", 100, null, 100));

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Last().Should().Be("| New | 100% (new) | – | 100% (new) |");
    }

    [Fact]
    public void Describe_Should_ShowRemovedAssembly()
    {
        var before = Report(80, 70, 90, new AssemblyCoverage("Gone", 10, null, 20));
        var after = Report(80, 70, 90);

        var actual = new CoverageChanges(before, after).Describe("abc");

        actual.Last().Should().Be("| Gone | removed | – | removed |");
    }

    [Fact]
    public void Parse_Should_ReadReportOfReportGenerator()
    {
        const string json = """{"summary":{"linecoverage":89.6,"branchcoverage":73.9,"methodcoverage":88.2},"coverage":{"assemblies":[{"name":"Core","coverage":95.9,"branchcoverage":null,"methodcoverage":97.1}]}}""";

        var actual = JsonSerializer.Deserialize(json, ReportGeneratorJson.Default.CoverageReport);

        actual.Should().BeEquivalentTo(Report(89.6, 73.9, 88.2, new AssemblyCoverage("Core", 95.9, null, 97.1)));
    }

    private static CoverageReport Report(double lines, double? branches, double? methods, params AssemblyCoverage[] assemblies) =>
        new(new(lines, branches, methods), new(assemblies));
}
