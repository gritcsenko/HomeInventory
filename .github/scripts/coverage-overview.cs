#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using HomeInventory.Scripts.Reports;

// Arguments: the JsonSummary report, the output file.
var report = await ReportGeneratorJson.Default.CoverageReport.ReadFileAsync(args[0]);
await File.WriteAllLinesAsync(args[1], new CoverageOverview(report).Describe());
