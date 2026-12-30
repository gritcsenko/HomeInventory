using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace HomeInventory.Tests.Framework.Http;

[UnitTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddDisposable")]
public sealed class ApiRequestTests : BaseTest
{
    private static readonly int[] _ids = [1, 2];
    private readonly RecordingHandler _handler = new();
    private readonly HttpClient _client;

    public ApiRequestTests()
    {
        _client = new(_handler) { BaseAddress = new("https://api.test/") };
        AddDisposable(_client);
    }

    [Theory]
    [InlineData("https://api.test/api/items", "api", "items")]
    [InlineData("https://api.test/api/items", "/api/items")]
    [InlineData("https://api.test/a%20b%3Fc", "a b?c")]
    [InlineData("https://api.test/", "/")]
    public async Task GetAsync_ShouldSendToUrl_OfSegments(string expected, params string[] segments)
    {
        var sut = _client.Request(segments);

        using var response = await sut.GetAsync(Cancellation.Token);

        _handler.Url.Should().Be(expected);
        _handler.Method.Should().Be(HttpMethod.Get);
    }

    [Fact]
    public async Task AppendPathSegment_ShouldNotChange_OriginalRequest()
    {
        var sut = _client.Request("items");

        var actual = sut.AppendPathSegment("1");

        using var original = await sut.GetAsync(Cancellation.Token);
        _handler.Url.Should().Be("https://api.test/items");
        using var appended = await actual.GetAsync(Cancellation.Token);
        _handler.Url.Should().Be("https://api.test/items/1");
    }

    [Fact]
    public async Task WithHeader_ShouldSendLastValue_WhenNameRepeats()
    {
        var expected = Fixture.Create<string>();
        var sut = _client.Request().WithHeader("X-Test", Fixture.Create<string>()).WithHeader("x-test", expected);

        using var response = await sut.GetAsync(Cancellation.Token);

        _handler.Headers.Should().ContainSingle().Which.Value.Should().Equal(expected);
    }

    [Fact]
    public async Task WithOAuthBearerToken_ShouldSendAuthorizationHeader()
    {
        var token = Fixture.Create<string>();
        var sut = _client.Request().WithOAuthBearerToken(token);

        using var response = await sut.GetAsync(Cancellation.Token);

        var header = _handler.Headers.Should().ContainSingle().Subject;
        header.Key.Should().Be("Authorization");
        header.Value.Should().Equal($"Bearer {token}");
    }

    [Fact]
    public async Task PostAsync_ShouldSendSameContent_Twice()
    {
        var expected = Fixture.Create<string>();
        using var content = new StringContent(expected);
        var sut = _client.Request();
        using var first = await sut.PostAsync(content, Cancellation.Token);

        using var second = await sut.PostAsync(content, Cancellation.Token);

        _handler.Method.Should().Be(HttpMethod.Post);
        _handler.Bodies.Should().Equal(expected, expected);
    }

    [Fact]
    public async Task PostJsonAsync_ShouldSendBody_AsJson()
    {
        var expected = Fixture.Create<string>();
        var sut = _client.Request();

        using var response = await sut.PostJsonAsync(new { Name = expected }, Cancellation.Token);

        _handler.Method.Should().Be(HttpMethod.Post);
        _handler.MediaType.Should().Be("application/json");
        _handler.Bodies.Should().Equal($$"""{"name":"{{expected}}"}""");
    }

    [Fact]
    public async Task GetAsync_ShouldReturnStatusAndHeaders_OfRedirect()
    {
        var location = new Uri("/other", UriKind.Relative);
        _handler.Response.StatusCode = HttpStatusCode.Found;
        _handler.Response.Headers.Location = location;
        var sut = _client.Request();

        using var actual = await sut.GetAsync(Cancellation.Token);

        actual.StatusCode.Should().Be(HttpStatusCode.Found);
        actual.Headers.Location.Should().Be(location);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task GetAsync_ShouldThrowWithStatusAndBody_WhenStatusIsError(HttpStatusCode status)
    {
        var body = Fixture.Create<string>();
        _handler.Response.StatusCode = status;
        _handler.Response.Content = new StringContent(body);
        var sut = _client.Request("items");

        Func<Task> action = () => sut.GetAsync(Cancellation.Token);

        var exception = (await action.Should().ThrowAsync<HttpRequestException>()).Which;
        exception.StatusCode.Should().Be(status);
        exception.Message.Should().Contain("GET /items").And.Contain(body);
    }

    [Fact]
    public async Task AllowAnyHttpStatus_ShouldReturnResponse_WhenStatusIsError()
    {
        _handler.Response.StatusCode = HttpStatusCode.BadRequest;
        var sut = _client.Request().AllowAnyHttpStatus();

        using var actual = await sut.GetAsync(Cancellation.Token);

        actual.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task WithOutput_ShouldWriteRequest_ToOutput()
    {
        var output = Substitute.For<ITestOutputHelper>();
        var sut = _client.Request("items").WithOutput(output);

        using var response = await sut.GetAsync(Cancellation.Token);

        output.Received(1).WriteLine("Sending GET to /items...");
    }

    [Fact]
    public async Task SetQueryParam_ShouldSendLastValue_WhenNameRepeats()
    {
        var sut = _client.Request("items").SetQueryParam("page", 1).SetQueryParam("text", "a&b c").SetQueryParam("page", 2);

        using var response = await sut.GetAsync(Cancellation.Token);

        _handler.Url.Should().Be("https://api.test/items?page=2&text=a%26b%20c");
    }

    [Fact]
    public async Task SetQueryParam_ShouldSendDate_InIsoFormat()
    {
        var sut = _client.Request().SetQueryParam("on", new DateOnly(2026, 12, 30)).SetQueryParam("since", new DateTimeOffset(2026, 12, 30, 1, 2, 3, TimeSpan.Zero));

        using var response = await sut.GetAsync(Cancellation.Token);

        _handler.Url.Should().Be("https://api.test/?on=2026-12-30&since=2026-12-30T01%3A02%3A03.0000000%2B00%3A00");
    }

    [Fact]
    public async Task SetQueryParam_ShouldRepeatName_ForEachItem()
    {
        var sut = _client.Request().SetQueryParam("id", _ids);

        using var response = await sut.GetAsync(Cancellation.Token);

        _handler.Url.Should().Be("https://api.test/?id=1&id=2");
    }

    [Fact]
    public async Task SetQueryParam_ShouldRemoveName_WhenCollectionIsEmpty()
    {
        var sut = _client.Request().SetQueryParam("id", 1).SetQueryParam("id", Array.Empty<int>());

        using var response = await sut.GetAsync(Cancellation.Token);

        _handler.Url.Should().Be("https://api.test/");
    }

    [Fact]
    public async Task PutJsonAsync_ShouldSendBody_AsJson()
    {
        var sut = _client.Request();

        using var response = await sut.PutJsonAsync(new { Id = 1 }, Cancellation.Token);

        _handler.Method.Should().Be(HttpMethod.Put);
        _handler.MediaType.Should().Be("application/json");
        _handler.Bodies.Should().Equal("""{"id":1}""");
    }

    [Fact]
    public async Task PatchJsonAsync_ShouldSendBody_AsJson()
    {
        var sut = _client.Request();

        using var response = await sut.PatchJsonAsync(new { Id = 1 }, Cancellation.Token);

        _handler.Method.Should().Be(HttpMethod.Patch);
        _handler.MediaType.Should().Be("application/json");
        _handler.Bodies.Should().Equal("""{"id":1}""");
    }

    [Fact]
    public async Task DeleteAsync_ShouldSendDelete()
    {
        var sut = _client.Request();

        using var response = await sut.DeleteAsync(Cancellation.Token);

        _handler.Method.Should().Be(HttpMethod.Delete);
    }

    [Fact]
    public async Task PostUrlEncodedAsync_ShouldSendFields_AsForm()
    {
        var fields = new Dictionary<string, string> { ["name"] = "a&b", ["page"] = "1" };
        var sut = _client.Request();

        using var response = await sut.PostUrlEncodedAsync(fields, Cancellation.Token);

        _handler.Method.Should().Be(HttpMethod.Post);
        _handler.MediaType.Should().Be("application/x-www-form-urlencoded");
        _handler.Bodies.Should().Equal("name=a%26b&page=1");
    }

    [Fact]
    public async Task PostMultipartAsync_ShouldSendFile_WithName()
    {
        var expected = Fixture.Create<string>();
        using var file = new StringContent(expected);
        var sut = _client.Request();

        using var response = await sut.PostMultipartAsync(form => form.Add(file, "photo", "photo.jpg"), Cancellation.Token);

        _handler.Method.Should().Be(HttpMethod.Post);
        _handler.MediaType.Should().Be("multipart/form-data");
        _handler.Bodies.Should().ContainSingle().Which.Should().Contain("name=photo; filename=photo.jpg").And.Contain(expected);
    }

    [Fact]
    public async Task SendAsync_ShouldSendMethod_WithoutContent()
    {
        var sut = _client.Request();

        using var response = await sut.SendAsync(HttpMethod.Head, content: null, Cancellation.Token);

        _handler.Method.Should().Be(HttpMethod.Head);
        _handler.Bodies.Should().BeEmpty();
    }

    [Fact]
    public void Path_ShouldJoinSegments_WithoutQuery()
    {
        var sut = _client.Request("api", "items").SetQueryParam("page", 1);

        var actual = sut.Path;

        actual.Should().Be("/api/items");
    }
}
