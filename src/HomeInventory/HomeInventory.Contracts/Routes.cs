namespace HomeInventory.Contracts;

public static class Routes
{
    public const string LogIn = "login";

    public static IEnumerable<string> Authentication { get; } = ["api", "authentication"];

    public static IEnumerable<string> Permissions { get; } = ["api", "permissions"];
}
