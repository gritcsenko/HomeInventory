using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Infrastructure.Persistence.Models;

namespace HomeInventory.Infrastructure.StorageManagement.Models;

internal class ProductAmountModel
{
    public required StorageAreaId StorageAreaId { get; init; }
    public required string ProductName { get; init; }
    public required AmountModel Amount { get; init; }
}
