namespace HomeInventory.Contracts.StorageManagement;

public sealed record AreaProductResponse(
    string Product,
    decimal Amount,
    string Unit);
