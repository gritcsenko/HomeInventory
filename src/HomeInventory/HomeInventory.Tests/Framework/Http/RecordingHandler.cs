using System.Net;

namespace HomeInventory.Tests.Framework.Http;

internal sealed class RecordingHandler : HttpMessageHandler
{
    public HttpResponseMessage Response { get; } = new(HttpStatusCode.OK);

    public HttpMethod Method { get; private set; } = HttpMethod.Trace;

    public string Url { get; private set; } = string.Empty;

    public IEnumerable<KeyValuePair<string, IEnumerable<string>>> Headers { get; private set; } = [];

    public string? MediaType { get; private set; }

    public ICollection<string> Bodies { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Method = request.Method;
        Url = request.RequestUri!.AbsoluteUri;
        Headers = request.Headers;
        if (request.Content is { } content)
        {
            MediaType = content.Headers.ContentType?.MediaType;
            Bodies.Add(await content.ReadAsStringAsync(cancellationToken));
        }

        return Response;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Response.Dispose();
        }

        base.Dispose(disposing);
    }
}
