using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Persistence.Models;

namespace HomeInventory.Infrastructure.Persistence.Mapping;

internal sealed class StorageAreaMapper : IPersistentMapper<StorageAreaModel, StorageArea, StorageAreaId>
{
    public StorageAreaModel ToPersistent(StorageArea entity) =>
        new()
        {
            Id = entity.Id,
            Name = entity.Name.Value,
            Products = ToNames(entity.Products),
        };

    public StorageAreaModel ToPersistent(StorageArea entity, StorageAreaModel existing)
    {
        existing.Name = entity.Name.Value;
        existing.Products = ToNames(entity.Products);
        return existing;
    }

    public IQueryable<StorageArea> FromPersistent(IQueryable<StorageAreaModel> queryable) =>
        queryable.Select(static x => new StorageArea(x.Id)
        {
            Name = new(x.Name),
            Products = ToProducts(x.Products),
        });

    private static IReadOnlyCollection<string> ToNames(IEnumerable<Product> products) => [.. products.Select(static p => p.Name)];

    private static IReadOnlyCollection<Product> ToProducts(IEnumerable<string> names) => [.. names.Select(static n => new Product(n))];
}
