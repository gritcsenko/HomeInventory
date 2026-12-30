using System.Text.Json.Serialization;
using HomeInventory.Modules.Interfaces;
using HomeInventory.Web.ErrorHandling.Interfaces;
using HomeInventory.Web.Framework.Infrastructure;
using HomeInventory.Web.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace HomeInventory.Web.ErrorHandling;

public sealed class WebErrorHandlingModule : BaseModule
{
    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        context.Services
            .AddSingleton(ErrorMappingBuilder.CreateDefault())
            .AddSingleton(static sp => sp.GetRequiredService<ErrorMappingBuilder>().Build())
            .AddTransient<HomeInventoryProblemDetailsFactory>()
            .AddTransient<ProblemDetailsFactory>(static sp => sp.GetRequiredService<HomeInventoryProblemDetailsFactory>())
            .AddTransient<IProblemDetailsFactory>(static sp => sp.GetRequiredService<HomeInventoryProblemDetailsFactory>())
            .AddScoped<ICorrelationIdContainer, CorrelationIdContainer>()
            .AddScoped<CorrelationIdMiddleware>()
            .Configure<RouteHandlerOptions>(static o => o.ThrowOnBadRequest = true)
            .Configure<JsonOptions>(static o =>
            {
                o.SerializerOptions.Converters.Add(new DataContractJsonConverter<Error>());
                o.SerializerOptions.AllowDuplicateProperties = false;
                o.SerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
                o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
                o.SerializerOptions.RespectNullableAnnotations = true;
                o.SerializerOptions.RespectRequiredConstructorParameters = true;
            });
    }

    public override async Task BuildAppAsync(IModuleBuildContext context, CancellationToken cancellationToken = default)
    {
        await base.BuildAppAsync(context, cancellationToken);

        context.ApplicationBuilder.UseMiddleware<CorrelationIdMiddleware>();
        context.ApplicationBuilder.UseExceptionHandler(new ExceptionHandlerOptions
        {
            ExceptionHandler = WriteProblemAsync,
            StatusCodeSelector = static exception => exception is BadHttpRequestException badRequest ? badRequest.StatusCode : StatusCodes.Status500InternalServerError,
            SuppressDiagnosticsCallback = static diagnostics => diagnostics.Exception is BadHttpRequestException,
        });
        context.ApplicationBuilder.UseStatusCodePages(static statusCodeContext => WriteProblemAsync(statusCodeContext.HttpContext));
    }

    private static Task WriteProblemAsync(HttpContext context) =>
        CreateProblem(context).ExecuteAsync(context);

    private static IResult CreateProblem(HttpContext context)
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>().NoneIfNull();

        return feature
            .Select(f => f.GetInvalidJsonErrors(context.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions))
            .Where(static errors => errors.Count > 0)
            .Select(errors => Results.Problem(context.RequestServices.GetRequiredService<IProblemDetailsFactory>().ConvertToProblem(errors, context.TraceIdentifier)))
            .IfNone(() => Results.Problem(detail: GetDetail(context, feature).OrDefault(), statusCode: context.Response.StatusCode));
    }

    private static Optional<string> GetDetail(HttpContext context, Optional<IExceptionHandlerFeature> feature) =>
        feature
            .Select(static f => f.Error.Message)
            .Where(_ => !context.RequestServices.GetRequiredService<IHostEnvironment>().IsProduction());
}
