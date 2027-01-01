namespace HomeInventory.Scripts.Reports;

/// <summary>Downloads avatars as data URIs. Images on GitHub cannot load other images, so the avatars have to be part of the panel.</summary>
public sealed class AvatarDownloader(HttpClient client)
{
    private readonly HttpClient _client = client;

    /// <summary>Downloads the avatars of committers by login.</summary>
    public async Task<IReadOnlyDictionary<string, string>> DownloadAsync(IEnumerable<Committer> committers, CancellationToken cancellationToken = default)
    {
        ICollection<Task<(string Login, string Picture)>> downloads = [];
        foreach (var committer in committers)
        {
            if (committer.AvatarUrl is { } url)
            {
                downloads.Add(DownloadAsync(committer.Login, url, cancellationToken));
            }
        }

        return (await Task.WhenAll(downloads)).ToDictionary();
    }

    private async Task<(string Login, string Picture)> DownloadAsync(string login, Uri url, CancellationToken cancellationToken)
    {
        using var response = await _client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        return (login, $"data:{response.Content.Headers.ContentType};base64,{Convert.ToBase64String(content)}");
    }
}
