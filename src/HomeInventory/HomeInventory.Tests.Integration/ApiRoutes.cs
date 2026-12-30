namespace HomeInventory.Tests.Integration;

internal static class ApiRoutes
{
    public static IEnumerable<string> Register { get; } = [.. Contracts.UserManagement.Routes.Base, Contracts.UserManagement.Routes.Register];

    public static IEnumerable<string> LogIn { get; } = [.. Contracts.Routes.Authentication, Contracts.Routes.LogIn];

    public static IEnumerable<string> Permissions => Contracts.Routes.Permissions;

    public static IEnumerable<string> OpenApiDocument { get; } = ["openapi", "v1.json"];
}
