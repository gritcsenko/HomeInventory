using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework.Models;

namespace HomeInventory.Infrastructure.Persistence.Models;

internal sealed class StorageAreaModel : IPersistentModel<StorageAreaId>
{
    public required StorageAreaId Id { get; init; }
    public required string Name { get; set; }
    public required ICollection<ProductAmountModel> Products { get; set; }
}
