using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using HomeInventory.Tests.Framework.Http;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class OpenApiDocumentTests : BaseTest
{
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();

    public OpenApiDocumentTests() => AddAsyncDisposable(_appFactory);

    [Theory]
    [InlineData("/api/users/manage/register", "post", "200", "400", "409")]
    [InlineData("/api/authentication/login", "post", "200", "400", "403")]
    [InlineData("/api/areas", "get", "200", "401", "403")]
    [InlineData("/api/permissions", "get", "200", "401", "403")]
    public async Task Document_ListsResponses_OfEndpoint(string path, string method, params string[] expected)
    {
        using var sut = _appFactory.CreateClient();

        var document = await sut.Request(ApiRoutes.OpenApiDocument).GetAsync(Cancellation.Token).ReceiveJson<JsonElement>(Cancellation.Token);

        var responses = document.GetProperty("paths").GetProperty(path).GetProperty(method).GetProperty("responses");
        responses.EnumerateObject().Select(static response => response.Name).Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Document_DescribesStatus_AsNumber()
    {
        using var sut = _appFactory.CreateClient();

        var document = await sut.Request(ApiRoutes.OpenApiDocument).GetAsync(Cancellation.Token).ReceiveJson<JsonElement>(Cancellation.Token);

        var status = document.GetProperty("components").GetProperty("schemas").GetProperty("ProblemDetails").GetProperty("properties").GetProperty("status");
        status.GetProperty("type").Should().BeArrayEqualTo(["null", "integer"]);
    }
}
