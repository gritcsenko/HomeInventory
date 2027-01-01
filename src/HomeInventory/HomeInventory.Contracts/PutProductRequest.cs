namespace HomeInventory.Contracts;

public sealed record PutProductRequest(
    string Product,
    decimal Amount,
    string Unit);
