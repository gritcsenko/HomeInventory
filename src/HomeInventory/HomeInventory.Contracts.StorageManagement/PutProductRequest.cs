namespace HomeInventory.Contracts.StorageManagement;

public sealed record PutProductRequest(
    string Product,
    decimal Amount,
    string Unit);
