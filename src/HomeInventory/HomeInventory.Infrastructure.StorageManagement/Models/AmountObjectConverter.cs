using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Infrastructure.StorageManagement.Models;

internal sealed class AmountObjectConverter(IAmountFactory factory) : ObjectConverter<ProductAmountModel, Amount>
{
    private readonly IAmountFactory _factory = factory;

    public override Result<Amount> TryConvert(ProductAmountModel source)
    {
        var unit = AmountUnit.Parse(source.UnitName);
        return _factory.Create(source.Value, unit);
    }
}
