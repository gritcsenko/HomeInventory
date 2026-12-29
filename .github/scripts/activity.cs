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

// Images on GitHub cannot load other images, so the avatars have to be part of the panel.
using var client = new HttpClient();
var avatars = await Task.WhenAll(statistics.TopCommitters.SelectMany(committer =>
    committer.AvatarUrl is { } url ? (IEnumerable<Task<(string Login, string Picture)>>)[DownloadAvatar(committer.Login, url)] : []));

await File.WriteAllTextAsync(args[5], new ActivityPanel(statistics, avatars.ToDictionary()).Draw(coverageChart).ToString());

async Task<(string Login, string Picture)> DownloadAvatar(string login, Uri url)
{
    using var response = await client.GetAsync(url);
    response.EnsureSuccessStatusCode();
    return (login, $"data:{response.Content.Headers.ContentType};base64,{Convert.ToBase64String(await response.Content.ReadAsByteArrayAsync())}");
}
