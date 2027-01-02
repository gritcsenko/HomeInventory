using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models;

namespace HomeInventory.Infrastructure.StorageManagement.Models;

internal sealed class StorageAreaMapper(AmountObjectConverter amountConverter) : IPersistentMapper<StorageAreaModel, StorageArea, StorageAreaId>
{
    private readonly AmountObjectConverter _amountConverter = amountConverter;

    public StorageAreaModel ToPersistent(StorageArea entity) =>
        new()
        {
            Id = entity.Id,
            Name = entity.Name.Value,
            Products = [.. entity.Products.Select(p => ToPersistent(p, entity.Id))],
        };

    public StorageAreaModel ToPersistent(StorageArea entity, StorageAreaModel existing)
    {
        existing.Name = entity.Name.Value;
        existing.Products = [.. entity.Products.Select(p => ToPersistent(p, existing))];
        return existing;
    }

    public IQueryable<StorageArea> FromPersistent(IQueryable<StorageAreaModel> queryable) =>
        queryable.Select(x => new StorageArea(x.Id)
        {
            Name = new(x.Name),
            Products = FromPersistent(x.Products, _amountConverter),
        });

    public StorageArea FromPersistent(StorageAreaModel model) =>
        new(model.Id)
        {
            Name = new(model.Name),
            Products = FromPersistent(model.Products, _amountConverter),
        };

    private static ProductAmountModel ToPersistent(ProductAmount product, StorageAreaModel existing) =>
        existing.Products
            .Where(m => m.ProductName == product.Product.Name)
            .ToOptional()
            .Match(
                onSome: model => ToPersistent(product, model),
                onNone: () => ToPersistent(product, existing.Id));

    private static ProductAmountModel ToPersistent(ProductAmount product, ProductAmountModel existing)
    {
        existing.Amount.Value = product.Amount.Value;
        existing.Amount.UnitName = product.Amount.Unit.Name;
        return existing;
    }

    private static ProductAmountModel ToPersistent(ProductAmount product, StorageAreaId areaId) =>
        new()
        {
            StorageAreaId = areaId,
            ProductName = product.Product.Name,
            Amount = ToPersistent(product.Amount),
        };

    private static AmountModel ToPersistent(Amount amount) =>
        new()
        {
            Value = amount.Value,
            UnitName = amount.Unit.Name,
        };

    private static IReadOnlyCollection<ProductAmount> FromPersistent(IEnumerable<ProductAmountModel> products, AmountObjectConverter amountConverter) =>
        [.. products.Select(m => new ProductAmount(new(m.ProductName), amountConverter.Convert(m.Amount)))];
}
