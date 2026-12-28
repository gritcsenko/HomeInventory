using System.Net.Http.Headers;
using System.Text.Json;
using Throw;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal static class ApiRequestBuilderExtensions
{
    extension(IApiRequestBuilder builder)
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Content will be disposed")]
        public IApiRequestBuilder WithJsonBody<TRequest>(TRequest requestBody, MediaTypeHeaderValue? mediaType = null, JsonSerializerOptions? options = null) =>
            builder.WithBody(JsonContent.Create(requestBody, mediaType, options));

        public async Task<TResponse> SendAsync<TResponse>(CancellationToken cancellationToken = default)
            where TResponse : class
        {
            var result = await builder.SendAsync();
            await result.EnsureSuccessStatusCodeAsync(cancellationToken);

            var body = await result.Content.ReadFromJsonAsync<TResponse>(cancellationToken);
            return body.ThrowIfNull().Value;
        }
    }

    private static async ValueTask EnsureSuccessStatusCodeAsync(this HttpResponseMessage result, CancellationToken cancellationToken = default)
    {
        if (result.IsSuccessStatusCode)
        {
            return;
        }

        var content = await result.Content.ReadAsStringAsync(cancellationToken);
        throw new HttpRequestException($"Response status code does not indicate success: {(int)result.StatusCode} ({result.ReasonPhrase}). Content: {content}");
    }
}
