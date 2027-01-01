using HomeInventory.Application;
using HomeInventory.Contracts;
using HomeInventory.Domain.Persistence;
using HomeInventory.Web.Authorization.Dynamic;
using HomeInventory.Web.Framework;
using HomeInventory.Web.Framework.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace HomeInventory.Web.Modules;

public sealed class AreaCarterModule : ApiCarterModule
{
    protected override IEnumerable<string> BasePath => AreaRoutes.Base;

    protected override void AddRoutes(RouteGroupBuilder group) =>
        group.MapGet("", GetAllAsync)
            .RequireDynamicAuthorization(PermissionType.ReadArea)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

    public static async Task<Results<Ok<IEnumerable<AreaResponse>>, ProblemHttpResult>> GetAllAsync([FromServices] IStorageAreaService areaService, [FromServices] IStorageAreaRepository areaRepository, HttpContext context, [FromServices] IProblemDetailsFactory problemDetailsFactory, [FromServices] IScopeAccessor scopeAccessor, [FromServices] ContractsMapper mapper, CancellationToken cancellationToken = default)
    {
        using var scope = scopeAccessor.GetScope<IStorageAreaRepository>().Set(areaRepository);

        var result = await areaService.GetAllAsync(new(), cancellationToken);
        return problemDetailsFactory.MatchToOk(result, mapper.ToResponse, context.TraceIdentifier);
    }
}
