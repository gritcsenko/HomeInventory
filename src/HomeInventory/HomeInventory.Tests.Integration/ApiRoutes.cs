using HomeInventory.Contracts;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Web.Framework;

namespace HomeInventory.Tests.Integration;

internal static class ApiRoutes
{
    public static IEnumerable<string> Register { get; } = ApiCarterModule.GetFullPath([.. Routes.Base, Routes.Register]);

    public static IEnumerable<string> LogIn { get; } = ApiCarterModule.GetFullPath([.. AuthenticationRoutes.Base, AuthenticationRoutes.LogIn]);

    public static IEnumerable<string> Permissions { get; } = ApiCarterModule.GetFullPath(PermissionRoutes.Base);

    public static IEnumerable<string> OpenApiDocument { get; } = ["openapi", "v1.json"];

    public static IEnumerable<string> AreaProducts(Ulid areaId) => ApiCarterModule.GetFullPath([.. AreaRoutes.Base, areaId.ToString(), AreaRoutes.Products]);
}
