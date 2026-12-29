using System.Net;
using System.Net.Http.Headers;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class AvatarDownloaderTests
{
    private static readonly Uri _annUrl = new("https://avatars.test/ann");
    private static readonly Uri _bobUrl = new("https://avatars.test/bob");

    [Fact]
    public async Task DownloadAsync_Should_ReturnPicturesAsDataUris()
    {
        using var handler = new FakeHandler(static url => url == _annUrl ? Picture("image/png", [1, 2, 3]) : Picture("image/jpeg", [4, 5, 6]));
        using var client = new HttpClient(handler, disposeHandler: false);
        var sut = new AvatarDownloader(client);

        var actual = await sut.DownloadAsync([new("ann", _annUrl, 2), new("bob", _bobUrl, 1)], TestContext.Current.CancellationToken);

        actual.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["ann"] = "data:image/png;base64,AQID",
            ["bob"] = "data:image/jpeg;base64,BAUG",
        });
    }

    [Fact]
    public async Task DownloadAsync_Should_SkipCommitterWithoutAvatar()
    {
        using var handler = new FakeHandler(static _ => Picture("image/png", [1, 2, 3]));
        using var client = new HttpClient(handler, disposeHandler: false);
        var sut = new AvatarDownloader(client);

        var actual = await sut.DownloadAsync([new("unknown", null, 2), new("bob", _bobUrl, 1)], TestContext.Current.CancellationToken);

        actual.Keys.Should().Equal("bob");
    }

    [Fact]
    public async Task DownloadAsync_Should_Throw_When_DownloadFails()
    {
        using var handler = new FakeHandler(static _ => new(HttpStatusCode.NotFound));
        using var client = new HttpClient(handler, disposeHandler: false);
        var sut = new AvatarDownloader(client);

        var actual = () => sut.DownloadAsync([new("ann", _annUrl, 1)], TestContext.Current.CancellationToken);

        (await actual.Should().ThrowAsync<HttpRequestException>()).Which.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static HttpResponseMessage Picture(string type, byte[] content) =>
        new(HttpStatusCode.OK) { Content = new ByteArrayContent(content) { Headers = { ContentType = new MediaTypeHeaderValue(type) } } };

    private sealed class FakeHandler(Func<Uri?, HttpResponseMessage> respond) : HttpMessageHandler
    {
        private readonly Func<Uri?, HttpResponseMessage> _respond = respond;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(_respond(request.RequestUri));
    }
}
