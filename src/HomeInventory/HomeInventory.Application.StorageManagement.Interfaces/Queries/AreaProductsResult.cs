using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Application.StorageManagement.Interfaces.Queries;

public sealed record AreaProductsResult(IReadOnlyCollection<ProductAmount> Products);
