#!/usr/bin/env -S dotnet --
#:include Reports/*.cs

using System.Xml.Linq;
using HomeInventory.Scripts.Reports;

// Arguments: the pages of GET /repos/{owner}/{repo}/issues for at least 3 months, the same for all open issues,
// the pages of GET /repos/{owner}/{repo}/activity for at least 3 months, the pages of commits.graphql for at least 3 months,
// the chart of coverage-history.cs by day, the output file.
var issues = await GitHubJson.Default.IssueArrayArray.ReadFileAsync(args[0]);
var openIssues = await GitHubJson.Default.IssueArrayArray.ReadFileAsync(args[1]);
var events = await GitHubJson.Default.RepositoryEventArrayArray.ReadFileAsync(args[2]);
var commitPages = await GitHubGraphJson.Default.CommitsPageArray.ReadFileAsync(args[3]);
var coverageChart = XElement.Parse(await File.ReadAllTextAsync(args[4]));

var activity = new RepositoryActivity(
    [.. issues.SelectMany(static page => page)],
    [.. openIssues.SelectMany(static page => page)],
    [.. events.SelectMany(static page => page)],
    [.. commitPages.SelectMany(static page => page.Commits)]);
var statistics = ActivityStatistics.Calculate(activity, TimeProvider.System.GetUtcNow());

using var client = new HttpClient();
var avatars = await new AvatarDownloader(client).DownloadAsync(statistics.Contributors.Select(static contributor => contributor.Committer));
await File.WriteAllTextAsync(args[5], new ActivityPanel(statistics, avatars).Draw(coverageChart).ToString());
