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
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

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
        });
        context.ApplicationBuilder.UseStatusCodePages(static statusCodeContext => WriteProblemAsync(statusCodeContext.HttpContext));
    }

    private static Task WriteProblemAsync(HttpContext context) =>
        Results.Problem(detail: GetDetail(context).OrDefault(), statusCode: context.Response.StatusCode)
            .ExecuteAsync(context);

    private static Optional<string> GetDetail(HttpContext context) =>
        context.Features.Get<IExceptionHandlerFeature>().NoneIfNull()
            .Select(f => f.Error.Message)
            .Where(_ => !context.RequestServices.GetRequiredService<IHostEnvironment>().IsProduction());
}
