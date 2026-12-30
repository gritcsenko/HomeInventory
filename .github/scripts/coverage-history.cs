#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Xml.Linq;
using HomeInventory.Scripts.Reports;

// Arguments: the output file, the Cobertura report of each of the last 25 builds.
var history = new CoverageHistory(args[1..].Select(static path => BuildCoverage.Parse(XElement.Load(path))));
await File.WriteAllTextAsync(args[0], history.Draw().ToString());
