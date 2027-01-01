#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Xml.Linq;
using HomeInventory.Scripts.Reports;

// Arguments: the output file, a directory with TRX reports for each run. A run has the name of its directory.
var runs = new TestRuns([
    .. args[1..].Select(static path =>
    {
        var directory = new DirectoryInfo(path);
        return TestRun.Parse(directory.Name, directory.EnumerateFiles("*.trx").Select(static file => XElement.Load(file.FullName)));
    }),
]);
await File.WriteAllLinesAsync(args[0], runs.Describe());
foreach (var test in runs.FindFlaky())
{
    Console.WriteLine($"::error title=Flaky test::{test}");
}
