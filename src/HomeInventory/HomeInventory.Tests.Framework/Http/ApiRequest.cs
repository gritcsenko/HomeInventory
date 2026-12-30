using System.Collections;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;

namespace HomeInventory.Tests.Framework.Http;

public sealed class ApiRequest
{
    private readonly State _state;

    internal ApiRequest(HttpClient client)
        : this(new State(client))
    {
    }

    private ApiRequest(State state) => _state = state;

    public string Path => _state.Path;

    public ApiRequest AppendPathSegment(string segment) => AppendPathSegments(segment);

    public ApiRequest AppendPathSegments(params IEnumerable<string> segments) =>
        new(_state with { Path = segments.SelectMany(SplitSegment).Aggregate(_state.Path, static (path, part) => $"{path}/{Uri.EscapeDataString(part)}") });

    public ApiRequest WithHeader(string name, string value) =>
        new(_state with { Headers = _state.Headers.SetItem(name, value) });

    public ApiRequest WithOAuthBearerToken(string token) => WithHeader("Authorization", $"Bearer {token}");

    public ApiRequest AllowAnyHttpStatus() => new(_state with { AllowsAnyStatus = true });

    public ApiRequest WithOutput(ITestOutputHelper output) => new(_state with { WriteLine = output.WriteLine });

    public ApiRequest SetQueryParam<TValue>(string name, TValue value)
        where TValue : notnull =>
        new(_state with { Query = SetItems(_state.Query, name, [.. GetItems(value).Select(Format)]) });

    public async Task<ApiResponse> GetAsync(CancellationToken cancellationToken) =>
        await SendAsync(HttpMethod.Get, content: null, cancellationToken);

    public async Task<ApiResponse> PostAsync(HttpContent content, CancellationToken cancellationToken) =>
        await SendAsync(HttpMethod.Post, content, cancellationToken);

    public async Task<ApiResponse> PostJsonAsync<TBody>(TBody body, CancellationToken cancellationToken) =>
        await SendJsonAsync(HttpMethod.Post, body, cancellationToken);

    public async Task<ApiResponse> PutJsonAsync<TBody>(TBody body, CancellationToken cancellationToken) =>
        await SendJsonAsync(HttpMethod.Put, body, cancellationToken);

    public async Task<ApiResponse> PatchJsonAsync<TBody>(TBody body, CancellationToken cancellationToken) =>
        await SendJsonAsync(HttpMethod.Patch, body, cancellationToken);

    public async Task<ApiResponse> DeleteAsync(CancellationToken cancellationToken) =>
        await SendAsync(HttpMethod.Delete, content: null, cancellationToken);

    public async Task<ApiResponse> PostUrlEncodedAsync(IEnumerable<KeyValuePair<string, string>> fields, CancellationToken cancellationToken)
    {
        using var content = new FormUrlEncodedContent(fields);
        return await SendAsync(HttpMethod.Post, content, cancellationToken);
    }

    public async Task<ApiResponse> PostMultipartAsync(Action<MultipartFormDataContent> build, CancellationToken cancellationToken)
    {
        using var content = new MultipartFormDataContent();
        build(content);
        return await SendAsync(HttpMethod.Post, content, cancellationToken);
    }

    private async Task<ApiResponse> SendJsonAsync<TBody>(HttpMethod method, TBody body, CancellationToken cancellationToken)
    {
        using var content = JsonContent.Create(body);
        return await SendAsync(method, content, cancellationToken);
    }

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Disposing the request would dispose the content, which belongs to the caller.")]
    public async Task<ApiResponse> SendAsync(HttpMethod method, HttpContent? content, CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(method, new Uri(_state.Url, UriKind.Relative)) { Content = content };
        foreach (var (name, value) in _state.Headers)
        {
            request.Headers.Add(name, value);
        }

        _state.WriteLine($"Sending {method} to {_state.Url}...");
        var response = await _state.Client.SendAsync(request, cancellationToken);
        if (_state.AllowsAnyStatus || response.StatusCode < HttpStatusCode.BadRequest)
        {
            return new(response);
        }

        using (response)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException($"{method} {_state.Url} failed with status {(int)response.StatusCode} ({response.ReasonPhrase}). Content: {body}", inner: null, response.StatusCode);
        }
    }

    private static string[] SplitSegment(string segment) => segment.Split('/', StringSplitOptions.RemoveEmptyEntries);

    private static ImmutableSortedDictionary<string, string> SetItems(ImmutableSortedDictionary<string, string> query, string name, IReadOnlyCollection<string> values) =>
        values.Count == 0
            ? query.Remove(name)
            : query.SetItem(name, string.Join('&', values.Select(value => $"{Uri.EscapeDataString(name)}={Uri.EscapeDataString(value)}")));

    private static IEnumerable<object> GetItems(object value) =>
        value is IEnumerable items and not string
            ? items.Cast<object>()
            : [value];

    private static string Format(object value) =>
        value is DateTime or DateTimeOffset or DateOnly or TimeOnly
            ? string.Create(CultureInfo.InvariantCulture, $"{value:O}")
            : string.Create(CultureInfo.InvariantCulture, $"{value}");

    private sealed record State(HttpClient Client)
    {
        public string Path { get; init; } = string.Empty;

        public ImmutableSortedDictionary<string, string> Query { get; init; } = ImmutableSortedDictionary.Create<string, string>(StringComparer.Ordinal);

        public string Url => Query.IsEmpty ? Path : $"{Path}?{string.Join('&', Query.Values)}";

        public bool AllowsAnyStatus { get; init; }

        public Action<string> WriteLine { get; init; } = static _ => { };

        public ImmutableDictionary<string, string> Headers { get; init; } = ImmutableDictionary.Create<string, string>(StringComparer.OrdinalIgnoreCase);
    }
}
