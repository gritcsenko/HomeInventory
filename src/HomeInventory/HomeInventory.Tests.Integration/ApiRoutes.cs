using HomeInventory.Contracts;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Web.Framework;

namespace HomeInventory.Tests.Integration;

internal static class ApiRoutes
{
    public static IEnumerable<string> Register { get; } = [ApiCarterModule.Root, .. Routes.Base, Routes.Register];

    public static IEnumerable<string> LogIn { get; } = [ApiCarterModule.Root, .. AuthenticationRoutes.Base, AuthenticationRoutes.LogIn];

    public static IEnumerable<string> Permissions { get; } = [ApiCarterModule.Root, .. PermissionRoutes.Base];

    public static IEnumerable<string> OpenApiDocument { get; } = ["openapi", "v1.json"];
}
