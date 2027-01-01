using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework.Models;

namespace HomeInventory.Infrastructure.Persistence.Models;

internal sealed class ProductModel : IPersistentModel<ProductId>
{
    public required ProductId Id { get; init; }
    public required string Name { get; init; }
    public required ProductAmountModel Amount { get; init; }
}
