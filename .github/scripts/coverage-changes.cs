#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Text.Json;
using HomeInventory.Scripts.Reports;

// Arguments: the JsonSummary reports of main and of the pull request, the commit of main, the output file.
var before = JsonSerializer.Deserialize(await File.ReadAllTextAsync(args[0]), ReportGeneratorJson.Default.CoverageReport)!;
var after = JsonSerializer.Deserialize(await File.ReadAllTextAsync(args[1]), ReportGeneratorJson.Default.CoverageReport)!;
await File.WriteAllLinesAsync(args[3], new CoverageChanges(before, after).Describe(args[2]));
