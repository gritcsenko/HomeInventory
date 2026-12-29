#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Globalization;
using System.Text.Json;
using HomeInventory.Scripts.Reports;

// Arguments: the most reports to find, the pages of GET /repos/{owner}/{repo}/actions/artifacts,
// the commits of main with the latest first, the output file.
var count = int.Parse(args[0], CultureInfo.InvariantCulture);
var pages = JsonSerializer.Deserialize(await File.ReadAllTextAsync(args[1]), GitHubJson.Default.ArtifactsPageArray)!;
var reports = new CoverageArtifacts(pages.SelectMany(static page => page.Artifacts)).Find(await File.ReadAllLinesAsync(args[2])).Take(count);
await File.WriteAllLinesAsync(args[3], reports.Select(static report => report.ToString()));
