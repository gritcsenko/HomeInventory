using HomeInventory.Contracts;
using HomeInventory.Web.Authorization.Dynamic;
using HomeInventory.Web.Framework;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace HomeInventory.Web.Modules;

public sealed class PermissionCarterModule : ApiCarterModule
{
    protected override IEnumerable<string> BasePath => PermissionRoutes.Base;

    protected override void AddRoutes(RouteGroupBuilder group) =>
        group.MapGet("", GetPermissionsAsync)
            .RequireDynamicAuthorization(PermissionType.ReadPermission)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

    public static Task<Ok<IEnumerable<string>>> GetPermissionsAsync([FromServices] PermissionList list, CancellationToken cancellationToken = default)
        => Task.FromResult(TypedResults.Ok(list.Select(static p => p.ToString())));
}
