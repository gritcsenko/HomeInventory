#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Xml.Linq;
using HomeInventory.Scripts.Reports;

// Arguments: "build" for equal steps between builds or "day" for the last 30 days, the output file, the Cobertura report of each build.
var builds = args[2..].Select(static path => BuildCoverage.Parse(XDocument.Load(path).Root!));
var chart = args[0] switch
{
    "build" => CoverageHistory.DrawByBuild(builds),
    "day" => CoverageHistory.DrawByDay(builds, TimeProvider.System.GetUtcNow()),
    _ => throw new ArgumentException($"Unknown step: {args[0]}"),
};
await File.WriteAllTextAsync(args[1], chart.ToString());
