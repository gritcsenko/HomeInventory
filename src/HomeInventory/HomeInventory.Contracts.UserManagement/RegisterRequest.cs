namespace HomeInventory.Contracts.UserManagement;

public sealed record RegisterRequest(
    string Email,
    string Password);
