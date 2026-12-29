#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using HomeInventory.Scripts.Reports;

// Arguments: the JsonSummary reports of main and of the pull request, the commit of main, the output file.
var before = await ReportGeneratorJson.Default.CoverageReport.ReadFileAsync(args[0]);
var after = await ReportGeneratorJson.Default.CoverageReport.ReadFileAsync(args[1]);
await File.WriteAllLinesAsync(args[3], new CoverageChanges(before, after).Describe(args[2]));
