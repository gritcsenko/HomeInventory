using System.Net;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using HomeInventory.Contracts;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Modules;
using HomeInventory.Web.ErrorHandling;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Diagnostics.Metrics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace HomeInventory.Tests.Systems.ErrorHandling;

[UnitTest]
public class WebErrorHandlingPipelineTests : BaseTest
{
    private readonly TestingLogger<ExceptionHandlerMiddleware> _logger = Substitute.For<TestingLogger<ExceptionHandlerMiddleware>>();

    [Fact]
    public async Task Pipeline_Should_HideExceptionMessage_InProduction()
    {
        var exception = new InvalidOperationException(Fixture.Create<string>());
        await using var app = await CreateAppAsync(Environments.Production);
        await using var scope = app.Services.CreateAsyncScope();
        await using var body = new MemoryStream();
        var context = CreateHttpContext(scope, body);
        var sut = CreateSut(app, _ => throw exception);

        await sut(context);

        var problem = ReadProblem(body);
        problem.Status.Should().Be(StatusCodes.Status500InternalServerError);
        problem.Detail.Should().BeNull();
    }

    [Fact]
    public async Task Pipeline_Should_ReturnExceptionMessage_InDevelopment()
    {
        var exception = new InvalidOperationException(Fixture.Create<string>());
        await using var app = await CreateAppAsync(Environments.Development);
        await using var scope = app.Services.CreateAsyncScope();
        await using var body = new MemoryStream();
        var context = CreateHttpContext(scope, body);
        var sut = CreateSut(app, _ => throw exception);

        await sut(context);

        var problem = ReadProblem(body);
        problem.Status.Should().Be(StatusCodes.Status500InternalServerError);
        problem.Detail.Should().Be(exception.Message);
    }

    [Fact]
    public async Task Pipeline_Should_KeepStatusCode_WhenRequestIsBad()
    {
        var exception = new BadHttpRequestException(Fixture.Create<string>(), StatusCodes.Status413PayloadTooLarge);
        await using var app = await CreateAppAsync(Environments.Production);
        await using var scope = app.Services.CreateAsyncScope();
        await using var body = new MemoryStream();
        var context = CreateHttpContext(scope, body);
        var sut = CreateSut(app, _ => throw exception);

        await sut(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status413PayloadTooLarge);
        ReadProblem(body).Status.Should().Be(StatusCodes.Status413PayloadTooLarge);
    }

    [Fact]
    public async Task Pipeline_Should_ReturnGeneralProblem_WhenJsonIsRejectedOutsideEndpoint()
    {
        var exception = new BadHttpRequestException(Fixture.Create<string>(), new JsonException());
        await using var app = await CreateAppAsync(Environments.Production);
        await using var scope = app.Services.CreateAsyncScope();
        await using var body = new MemoryStream();
        var context = CreateHttpContext(scope, body);
        var sut = CreateSut(app, _ => throw exception);

        await sut(context);

        var problem = ReadProblem(body);
        problem.Status.Should().Be(StatusCodes.Status400BadRequest);
        problem.Detail.Should().BeNull();
    }

    [Fact]
    public async Task Pipeline_Should_ReturnProblem_WhenErrorHasNoBody()
    {
        await using var app = await CreateAppAsync(Environments.Production);
        await using var scope = app.Services.CreateAsyncScope();
        await using var body = new MemoryStream();
        var context = CreateHttpContext(scope, body);
        var sut = CreateSut(app, static context =>
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return Task.CompletedTask;
        });

        await sut(context);

        ReadProblem(body).Status.Should().Be(StatusCodes.Status404NotFound);
    }

    [Theory]
    [InlineData("""{"email":"a@example.test","password":null}""")]
    [InlineData("""{"email":"a@example.test"}""")]
    public async Task JsonOptions_Should_RejectNullOrMissingProperty(string json)
    {
        await using var app = await CreateAppAsync(Environments.Production);
        var sut = app.Services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;

        var act = () => JsonSerializer.Deserialize<LoginRequest>(json, sut);

        act.Should().Throw<JsonException>();
    }

    [Theory]
    [InlineData("""{"email":"a@example.test","password":null}""", "'password' is not valid.")]
    [InlineData("""{"email":1,"password":"Passw0rd!x1"}""", "'email' is not valid.")]
    [InlineData("""{"email":"a@example.test","email":"b@example.test","password":"Passw0rd!x1"}""", "'email' is not valid.")]
    [InlineData("""{"email":"a@example.test","password":"Passw0rd!x1","isAdmin":true}""", "'isAdmin' is not valid.")]
    [InlineData("""{"email":"a@example.test"}""", "'password' is missing.")]
    public async Task Pipeline_Should_NameInvalidProperty_InProduction(string json, string expected)
    {
        await using var app = await CreateAppAsync(Environments.Production);
        app.MapPost("/", static (LoginRequest request) => request.Email);
        await app.StartAsync(Cancellation.Token);
        using var sut = app.GetTestClient();
        using var content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json);

        using var response = await sut.PostAsync(new Uri("/", UriKind.Relative), content, Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = (await response.Content.ReadFromJsonAsync<ProblemDetails>(Cancellation.Token))!;
        problem.Detail.Should().Be(expected);
    }

    [Fact]
    public async Task Pipeline_Should_ReturnGeneralProblem_WhenEndpointHasNoJsonContract()
    {
        await using var app = await CreateAppAsync(Environments.Production);
        app.MapGet("/", static string () => throw new BadHttpRequestException("Bad request", new JsonException("Invalid", "$", lineNumber: null, bytePositionInLine: null)));
        await app.StartAsync(Cancellation.Token);
        using var sut = app.GetTestClient();

        using var response = await sut.GetAsync(new Uri("/", UriKind.Relative), Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = (await response.Content.ReadFromJsonAsync<ProblemDetails>(Cancellation.Token))!;
        problem.Detail.Should().BeNull();
    }

    [Fact]
    public async Task Pipeline_Should_NotLogError_WhenRequestIsBad()
    {
        await using var app = await CreateAppAsync(Environments.Production);
        app.MapGet("/", static string () => throw new BadHttpRequestException("Bad request"));
        await app.StartAsync(Cancellation.Token);
        using var sut = app.GetTestClient();

        using var response = await sut.GetAsync(new Uri("/", UriKind.Relative), Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        _logger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception?>(), Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task Pipeline_Should_LogError_WhenExceptionIsUnexpected()
    {
        var exception = new InvalidOperationException(Fixture.Create<string>());
        await using var app = await CreateAppAsync(Environments.Production);
        app.MapGet("/", string () => throw exception);
        await app.StartAsync(Cancellation.Token);
        using var sut = app.GetTestClient();

        using var response = await sut.GetAsync(new Uri("/", UriKind.Relative), Cancellation.Token);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        _logger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), exception, Arg.Any<Func<object, Exception?, string>>());
    }

    private async Task<WebApplication> CreateAppAsync(string environment)
    {
        var module = new WebErrorHandlingModule();
        var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions { EnvironmentName = environment });
        await module.AddServicesAsync(new ModuleServicesContext(builder.Services, builder.Configuration, Substitute.For<IMetricsBuilder>(), Substitute.For<IFeatureManager>(), [module]), Cancellation.Token);
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(IdSuppliers.Ulid);
        builder.Services.AddSingleton(CreateLoggerFactory());
        var app = builder.Build();
        await module.BuildAppAsync(new ModuleBuildContext<WebApplication>(app), Cancellation.Token);
        return app;
    }

    private ILoggerFactory CreateLoggerFactory()
    {
        var factory = Substitute.For<ILoggerFactory>();
        factory.CreateLogger(typeof(ExceptionHandlerMiddleware).FullName!).Returns(_logger);
        return factory;
    }

    private static DefaultHttpContext CreateHttpContext(AsyncServiceScope scope, Stream body) =>
        new() { RequestServices = scope.ServiceProvider, Response = { Body = body } };

    private static RequestDelegate CreateSut(IApplicationBuilder app, RequestDelegate endpoint)
    {
        app.Run(endpoint);
        return app.Build();
    }

    private static ProblemDetails ReadProblem(MemoryStream body) =>
        JsonSerializer.Deserialize<ProblemDetails>(body.ToArray(), JsonSerializerOptions.Web)!;
}
