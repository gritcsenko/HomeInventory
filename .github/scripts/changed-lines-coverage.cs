#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using HomeInventory.Scripts.Reports;

// Arguments: the output of git diff --unified=0, the LCOV report, the directory of the repository with a slash at the end, the output file.
var diff = new Diff(File.ReadLinesAsync(args[0]));
var report = await LcovReport.ReadAsync(File.ReadLinesAsync(args[1]), args[2]);
await File.WriteAllLinesAsync(args[3], await new ChangedLinesCoverage(diff, report).DescribeAsync());
