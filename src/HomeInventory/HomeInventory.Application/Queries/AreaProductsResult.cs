using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Application.Queries;

public sealed record AreaProductsResult(IReadOnlyCollection<ProductAmount> Products);
