using HomeInventory.Domain.Entities;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Persistence.Models;
using Riok.Mapperly.Abstractions;

namespace HomeInventory.Infrastructure.Persistence.Mapping;

[Mapper]
internal sealed partial class ProductMapper(AmountObjectConverter amountConverter)
{
    private readonly AmountObjectConverter _amountConverter = amountConverter;

    public partial ProductModel ToPersistent(Product entity);

    public partial Product FromPersistent(ProductModel model);

    [MapProperty([nameof(Amount.Unit), nameof(AmountUnit.Name)], nameof(ProductAmountModel.UnitName))]
    private partial ProductAmountModel ToPersistent(Amount amount);

    private Amount FromPersistent(ProductAmountModel model) => _amountConverter.Convert(model);
}
