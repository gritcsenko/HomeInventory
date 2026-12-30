namespace HomeInventory.Scripts.Reports;

/// <summary>Shows the code coverage of a build and of each class as Markdown.</summary>
public sealed class CoverageOverview(CoverageReport report)
{
    private readonly CoverageReport _report = report;

    public IEnumerable<string> Describe() =>
    [
        "# Summary",
        .. DescribeSummary(_report.Summary),
        "",
        "## Coverage",
        .. _report.Coverage.Assemblies.SelectMany(DescribeAssembly),
    ];

    private static IEnumerable<string> DescribeSummary(CoverageSummary summary) =>
    [
        "<details open><summary>Summary</summary>",
        "",
        "|||",
        "|:---|:---|",
        $"| Generated on: | {summary.GeneratedOn:MM/dd/yyyy - HH:mm:ss} |",
        $"| Parser: | {summary.Parser} |",
        $"| Assemblies: | {summary.Assemblies} |",
        $"| Classes: | {summary.Classes} |",
        $"| Files: | {summary.Files} |",
        $"| **Line coverage:** | {summary.LineCoverage}% ({summary.CoveredLines} of {summary.CoverableLines}) |",
        $"| Covered lines: | {summary.CoveredLines} |",
        $"| Uncovered lines: | {summary.UncoveredLines} |",
        $"| Coverable lines: | {summary.CoverableLines} |",
        $"| Total lines: | {summary.TotalLines} |",
        $"| **Branch coverage:** | {summary.BranchCoverage}% ({summary.CoveredBranches} of {summary.TotalBranches}) |",
        $"| Covered branches: | {summary.CoveredBranches} |",
        $"| Total branches: | {summary.TotalBranches} |",
        $"| **Method coverage:** | {summary.MethodCoverage}% ({summary.CoveredMethods} of {summary.TotalMethods}) |",
        $"| Covered methods: | {summary.CoveredMethods} |",
        $"| Total methods: | {summary.TotalMethods} |",
        "",
        "</details>",
    ];

    private static IEnumerable<string> DescribeAssembly(AssemblyCoverage assembly) =>
    [
        $"<details><summary>{assembly.Name} - {assembly.Coverage}%</summary>",
        "",
        "|**Name**|**Line**|**Branch**|**Method**|",
        "|:---|---:|---:|---:|",
        $"|**{assembly.Name}**|{assembly.Coverage:**0.#'%**'}|{assembly.BranchCoverage:**0.#'%**'}|{assembly.MethodCoverage:**0.#'%**'}|",
        .. assembly.ClassesInAssembly.Select(DescribeClass),
        "",
        "</details>",
    ];

    private static string DescribeClass(ClassCoverage type)
    {
        const int longestLine = 75;
        var name = string.Join("<br/>", type.Name.Chunk(longestLine).Select(static part => new string(part)));
        return $"|{name}|{type.Coverage:0.#'%'}|{type.BranchCoverage:0.#'%'}|{type.MethodCoverage:0.#'%'}|";
    }
}
