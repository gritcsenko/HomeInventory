#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using HomeInventory.Scripts.Reports;

// Arguments: the JsonSummary reports of main and of the pull request. Fails if the pull request lowers the coverage.
var before = await ReportGeneratorJson.Default.CoverageReport.ReadFileAsync(args[0]);
var after = await ReportGeneratorJson.Default.CoverageReport.ReadFileAsync(args[1]);
var drops = new CoverageChanges(before, after).FindDrops().ToArray();
foreach (var drop in drops)
{
    Console.WriteLine($"::error title=Coverage is lowered::{drop}");
}

return drops.Length == 0 ? 0 : 1;
