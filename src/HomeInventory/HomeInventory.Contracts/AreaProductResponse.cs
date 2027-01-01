namespace HomeInventory.Contracts;

public sealed record AreaProductResponse(
    string Product,
    decimal Amount,
    string Unit);
