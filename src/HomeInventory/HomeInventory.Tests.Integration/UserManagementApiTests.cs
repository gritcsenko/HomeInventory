using System.Diagnostics.CodeAnalysis;
using System.Net;
using AwesomeAssertions.Execution;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Domain.UserManagement.Errors;
using HomeInventory.Tests.Framework.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeInventory.Tests.Integration;

[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddDisposable")]
public sealed class UserManagementApiTests : BaseIntegrationTest
{
    private readonly JsonContent _content;

    public UserManagementApiTests(ITestOutputHelper testOutputHelper)
        : base(testOutputHelper)
    {
        Fixture.CustomizeRegisterRequest();
        var request = Fixture.Create<RegisterRequest>();
        _content = JsonContent.Create(request);
        AddDisposable(_content);
    }

    [Fact]
    [TestPriority(1)]
    public void VerifyEndpoints()
    {
        var endpoints = GetEndpoints();

        using var scope = new AssertionScope();
        endpoints.Should().ContainEndpoint(Request(ApiRoutes.Register).Path, HttpMethods.Post)
            .Which.Metadata.Should().ContainSingle(static x => x is AllowAnonymousAttribute);
    }

    [Fact]
    [TestPriority(2)]
    public async Task Register_ReturnsSuccess()
    {
        using var response = await Request(ApiRoutes.Register).PostAsync(_content, Cancellation.Token);
        var body = await response.GetJsonAsync<RegisterResponse>(Cancellation.Token);

        using var scope = new AssertionScope();
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.Should().NotBeNull();
        body.UserId.Should().NotBeEmpty();
    }

    [Fact]
    [TestPriority(3)]
    public async Task RegisterSameTwice_ReturnsFailure()
    {
        using var registered = await Request(ApiRoutes.Register).PostAsync(_content, Cancellation.Token);
        using var response = await Request(ApiRoutes.Register).AllowAnyHttpStatus().PostAsync(_content, Cancellation.Token);
        // ReSharper disable once UnusedVariable
#pragma warning disable S1481
        var text = await response.GetStringAsync(Cancellation.Token);
#pragma warning restore S1481
        var body = await response.GetJsonAsync<ProblemDetails>(Cancellation.Token);

        using var scope = new AssertionScope();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        body.Should().NotBeNull();
        body.Type.Should().Be("https://tools.ietf.org/html/rfc9110#section-15.5.10");
        body.Status.Should().Be(StatusCodes.Status409Conflict);
        body.Title.Should().Be(nameof(DuplicateEmailError));
        body.Detail.Should().Be(DuplicateEmailError.DefaultMessage);
        body.Instance.Should().BeNull();
        body.Extensions.Should().ContainKey("traceId")
            .WhoseValue.Should().BeJsonElement()
            .Which.GetString().Should().NotBeNullOrEmpty();
        body.Extensions.Should().ContainKey("errorCodes")
            .WhoseValue.Should().BeJsonElement()
            .Which.Should().BeArrayEqualTo([nameof(DuplicateEmailError)]);
#pragma warning disable CA1308 // Normalize strings to uppercase
        body.Extensions.Should().ContainKey("errors")
            .WhoseValue.Should().BeJsonElement()
            .Which.Should().BeArray(static e => e.Should().HaveProperty(nameof(DuplicateEmailError.Message).ToCamelCase())
                .Which.Should().HaveValue(DuplicateEmailError.DefaultMessage));
#pragma warning restore CA1308 // Normalize strings to uppercase
    }
}
