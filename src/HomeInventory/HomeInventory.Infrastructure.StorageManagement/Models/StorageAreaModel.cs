using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Infrastructure.Framework.Models;

namespace HomeInventory.Infrastructure.StorageManagement.Models;

internal sealed class StorageAreaModel : IPersistentModel<StorageAreaId>
{
    public required StorageAreaId Id { get; init; }
    public required string Name { get; init; }
    public required ICollection<ProductAmountModel> Products { get; init; }
}
