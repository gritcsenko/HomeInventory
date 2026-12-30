#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Globalization;
using HomeInventory.Scripts.Reports;

// Arguments: the JsonSummary report, the lowest line coverage in percent. Fails if the line coverage is lower or nothing is measured.
var report = await ReportGeneratorJson.Default.CoverageReport.ReadFileAsync(args[0]);
var minimum = int.Parse(args[1], CultureInfo.InvariantCulture);
if (report.Summary.Lines.Reaches(minimum))
{
    return 0;
}

Console.WriteLine($"::error title=Coverage is too low::Line coverage must be at least {minimum}%: {report.Summary.Lines} lines are covered.");
return 1;
