namespace HomeInventory.Tests.Framework.Http;

public static class ApiRoutes
{
    public const string RegisterSegment = "register";

    public static IEnumerable<string> UserManagement { get; } = ["api", "users", "manage"];

    public static IEnumerable<string> Register { get; } = [.. UserManagement, RegisterSegment];

    public static IEnumerable<string> LogIn { get; } = ["api", "authentication", "login"];

    public static IEnumerable<string> Permissions { get; } = ["api", "permissions"];

    public static IEnumerable<string> OpenApiDocument { get; } = ["openapi", "v1.json"];
}
