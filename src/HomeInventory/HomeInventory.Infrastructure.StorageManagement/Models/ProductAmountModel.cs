using HomeInventory.Infrastructure.Persistence.Models;

namespace HomeInventory.Infrastructure.StorageManagement.Models;

internal class ProductAmountModel
{
    public required string ProductName { get; init; }
    public required AmountModel Amount { get; init; }
}
