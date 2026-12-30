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

        public async Task<TResponse> SendAsync<TResponse>()
            where TResponse : class
        {
            var result = await builder.SendAsync();
            await result.EnsureSuccessStatusCodeAsync();

            var body = await result.Content.ReadFromJsonAsync<TResponse>();
            return body.ThrowIfNull().Value;
        }
    }

    extension(HttpResponseMessage result)
    {
        private async ValueTask EnsureSuccessStatusCodeAsync()
        {
            if (result.IsSuccessStatusCode)
            {
                return;
            }

            var content = await result.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Response status code does not indicate success: {(int)result.StatusCode} ({result.ReasonPhrase}). Content: {content}");
        }
    }
}
