namespace HomeInventory.Contracts.UserManagement;

public static class Routes
{
    public const string Register = "register";

    public static IEnumerable<string> Base { get; } = ["api", "users", "manage"];
}
