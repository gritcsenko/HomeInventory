using System.Text.Json;
using HomeInventory.Contracts;
using HomeInventory.Modules;
using HomeInventory.Web.ErrorHandling;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.Metrics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace HomeInventory.Tests.Systems.ErrorHandling;

[UnitTest]
public class WebErrorHandlingPipelineTests : BaseTest
{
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

    [Fact]
    public async Task JsonOptions_Should_RejectNull_ForNonNullableProperty()
    {
        await using var app = await CreateAppAsync(Environments.Production);
        var sut = app.Services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;

        var act = () => JsonSerializer.Deserialize<LoginRequest>("""{"email":"a@example.test","password":null}""", sut);

        act.Should().Throw<JsonException>();
    }

    [Fact]
    public async Task JsonOptions_Should_RejectMissingProperty()
    {
        await using var app = await CreateAppAsync(Environments.Production);
        var sut = app.Services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;

        var act = () => JsonSerializer.Deserialize<LoginRequest>("""{"email":"a@example.test"}""", sut);

        act.Should().Throw<JsonException>();
    }

    private async Task<WebApplication> CreateAppAsync(string environment)
    {
        var module = new WebErrorHandlingModule();
        var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions { EnvironmentName = environment });
        await module.AddServicesAsync(new ModuleServicesContext(builder.Services, builder.Configuration, Substitute.For<IMetricsBuilder>(), Substitute.For<IFeatureManager>(), [module]), Cancellation.Token);
        var app = builder.Build();
        await module.BuildAppAsync(new ModuleBuildContext<WebApplication>(app), Cancellation.Token);
        return app;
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
