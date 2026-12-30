using HomeInventory.Contracts;
using HomeInventory.Contracts.UserManagement;

namespace HomeInventory.Tests.Integration;

internal static class ApiRoutes
{
    public static IEnumerable<string> Register { get; } = [.. Routes.Base, Routes.Register];

    public static IEnumerable<string> LogIn { get; } = [.. AuthenticationRoutes.Base, AuthenticationRoutes.LogIn];

    public static IEnumerable<string> Permissions { get; } = PermissionRoutes.Base;

    public static IEnumerable<string> OpenApiDocument { get; } = ["openapi", "v1.json"];
}
