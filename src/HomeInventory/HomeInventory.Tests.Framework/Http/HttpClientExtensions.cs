namespace HomeInventory.Tests.Framework.Http;

public static class HttpClientExtensions
{
    public static ApiRequest Request(this HttpClient client, params IEnumerable<string> segments) =>
        new ApiRequest(client).AppendPathSegments(segments);
}
