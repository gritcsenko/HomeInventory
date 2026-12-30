#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Globalization;
using HomeInventory.Scripts.Reports;

// Arguments: the most reports to find, the pages of GET /repos/{owner}/{repo}/actions/artifacts,
// the commits of main with the latest first, the output file.
var count = int.Parse(args[0], CultureInfo.InvariantCulture);
var pages = await GitHubJson.Default.ArtifactsPageArray.ReadFileAsync(args[1]);
var reports = new CoverageArtifacts(pages.SelectMany(static page => page.Artifacts)).FindAsync(File.ReadLinesAsync(args[2])).Take(count);
await File.WriteAllLinesAsync(args[3], await reports.Select(static report => report.ToString()).ToArrayAsync());
