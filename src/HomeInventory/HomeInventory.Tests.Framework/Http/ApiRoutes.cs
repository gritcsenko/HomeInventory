namespace HomeInventory.Tests.Framework.Http;

public static class ApiRoutes
{
    public static IEnumerable<string> Register { get; } = ["api", "users", "manage", "register"];

    public static IEnumerable<string> LogIn { get; } = ["api", "authentication", "login"];

    public static IEnumerable<string> Permissions { get; } = ["api", "permissions"];

    public static IEnumerable<string> OpenApiDocument { get; } = ["openapi", "v1.json"];
}
