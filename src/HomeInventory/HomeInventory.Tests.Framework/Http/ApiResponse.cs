using System.Net;
using System.Net.Http.Headers;

namespace HomeInventory.Tests.Framework.Http;

public sealed class ApiResponse : IDisposable
{
    private readonly HttpResponseMessage _message;

    internal ApiResponse(HttpResponseMessage message) => _message = message;

    public HttpStatusCode StatusCode => _message.StatusCode;

    public HttpResponseHeaders Headers => _message.Headers;

    public async Task<TBody> GetJsonAsync<TBody>(CancellationToken cancellationToken)
        where TBody : notnull =>
        await _message.Content.ReadFromJsonAsync<TBody>(cancellationToken)
            ?? throw new InvalidOperationException($"The response body is null instead of {typeof(TBody).Name}");

    public Task<string> GetStringAsync(CancellationToken cancellationToken) => _message.Content.ReadAsStringAsync(cancellationToken);

    public Task<byte[]> GetBytesAsync(CancellationToken cancellationToken) => _message.Content.ReadAsByteArrayAsync(cancellationToken);

    public Task<Stream> GetStreamAsync(CancellationToken cancellationToken) => _message.Content.ReadAsStreamAsync(cancellationToken);

    public void Dispose() => _message.Dispose();
}
