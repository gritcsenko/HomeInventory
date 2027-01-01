namespace HomeInventory.Infrastructure.Persistence.Models;

internal class ProductAmountModel
{
    public required string ProductName { get; init; }
    public required decimal Value { get; set; }
    public required string UnitName { get; set; }
}
