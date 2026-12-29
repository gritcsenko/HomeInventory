#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Text.Json;
using System.Xml.Linq;
using HomeInventory.Scripts.Reports;

// Arguments: the pages of GET /repos/{owner}/{repo}/issues for at least 60 days, the same for all open issues,
// the pages of GET /repos/{owner}/{repo}/activity for at least 60 days, the pages of commits.graphql for 30 days,
// the chart of coverage-history.cs by day, the output file.
var issues = JsonSerializer.Deserialize(await File.ReadAllTextAsync(args[0]), GitHubJson.Default.IssueArrayArray)!;
var openIssues = JsonSerializer.Deserialize(await File.ReadAllTextAsync(args[1]), GitHubJson.Default.IssueArrayArray)!;
var events = JsonSerializer.Deserialize(await File.ReadAllTextAsync(args[2]), GitHubJson.Default.RepositoryEventArrayArray)!;
var commitPages = JsonSerializer.Deserialize(await File.ReadAllTextAsync(args[3]), GitHubGraphJson.Default.CommitsPageArray)!;
var coverageChart = XElement.Parse(await File.ReadAllTextAsync(args[4]));

var activity = new RepositoryActivity(
    [.. issues.SelectMany(static page => page)],
    [.. openIssues.SelectMany(static page => page)],
    [.. events.SelectMany(static page => page)],
    [.. commitPages.SelectMany(static page => page.Commits)]);
var statistics = ActivityStatistics.Calculate(activity, TimeProvider.System.GetUtcNow());

using var client = new HttpClient();
var avatars = await new AvatarDownloader(client).DownloadAsync(statistics.TopCommitters);
await File.WriteAllTextAsync(args[5], new ActivityPanel(statistics, avatars).Draw(coverageChart).ToString());
