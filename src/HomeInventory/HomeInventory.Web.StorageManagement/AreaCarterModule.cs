using System.Diagnostics.CodeAnalysis;
using System.Reactive.Disposables;
using HomeInventory.Application.StorageManagement.Interfaces;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Web.Authorization.Dynamic;
using HomeInventory.Web.Framework;
using HomeInventory.Web.Framework.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace HomeInventory.Web.StorageManagement;

[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
public sealed class AreaCarterModule : ApiCarterModule
{
    protected override IEnumerable<string> BasePath => AreaRoutes.Base;

    protected override void AddRoutes(RouteGroupBuilder group)
    {
        group.MapGet("", GetAllAsync)
            .RequireDynamicAuthorization(PermissionType.ReadArea)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        var products = group.MapGroup(RoutePatterns.FromSegments("{areaId}", AreaRoutes.Products));

        products.MapGet("", GetProductsAsync)
            .RequireDynamicAuthorization(PermissionType.ReadArea)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        products.MapPost("", PutProductAsync)
            .RequireDynamicAuthorization(PermissionType.UpdateArea)
            .WithValidationOf<PutProductRequest>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    public static async Task<Results<Ok<IEnumerable<AreaResponse>>, ProblemHttpResult>> GetAllAsync([FromServices] IStorageAreaService areaService, [FromServices] IStorageAreaRepository areaRepository, HttpContext context, [FromServices] IProblemDetailsFactory problemDetailsFactory, [FromServices] IScopeAccessor scopeAccessor, [FromServices] ContractsMapper mapper, CancellationToken cancellationToken = default)
    {
        using var scope = scopeAccessor.GetScope<IStorageAreaRepository>().Set(areaRepository);

        var result = await areaService.GetAllAsync(new(), cancellationToken);
        return problemDetailsFactory.MatchToOk(result, mapper.ToResponse, context.TraceIdentifier);
    }

    public static async Task<Results<Ok<IEnumerable<AreaProductResponse>>, ProblemHttpResult>> GetProductsAsync([FromRoute] Ulid areaId, [FromServices] IStorageAreaService areaService, [FromServices] IStorageAreaRepository areaRepository, HttpContext context, [FromServices] IProblemDetailsFactory problemDetailsFactory, [FromServices] IScopeAccessor scopeAccessor, [FromServices] ContractsMapper mapper, CancellationToken cancellationToken = default)
    {
        using var scope = scopeAccessor.GetScope<IStorageAreaRepository>().Set(areaRepository);

        var result = await areaService.GetProductsAsync(new(new(areaId)), cancellationToken);
        return problemDetailsFactory.MatchToOk(result, mapper.ToResponse, context.TraceIdentifier);
    }

    public static async Task<Results<NoContent, ProblemHttpResult>> PutProductAsync([FromRoute] Ulid areaId, [FromBody] PutProductRequest body, [FromServices] IStorageAreaService areaService, [FromServices] IStorageAreaRepository areaRepository, [FromServices] IUnitOfWork unitOfWork, HttpContext context, [FromServices] IScopeAccessor scopeAccessor, [FromServices] IProblemDetailsFactory problemDetailsFactory, [FromServices] ContractsMapper mapper, CancellationToken cancellationToken = default)
    {
        using var scopes = new CompositeDisposable(
            scopeAccessor.GetScope<IStorageAreaRepository>().Set(areaRepository),
            scopeAccessor.GetScope<IUnitOfWork>().Set(unitOfWork));

        var result = await mapper.ToCommand(body, areaId)
            .SelectManyAsync(command => areaService.PutProductAsync(command, cancellationToken));
        return result.Match<Results<NoContent, ProblemHttpResult>>(
            static _ => TypedResults.NoContent(),
            error => TypedResults.Problem(problemDetailsFactory.ConvertToProblem([error], context.TraceIdentifier)));
    }
}
