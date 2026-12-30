namespace HomeInventory.Contracts;

public static class AuthenticationRoutes
{
    public const string LogIn = "login";

    public static IEnumerable<string> Base { get; } = ["api", "authentication"];
}
