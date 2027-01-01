using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Persistence.Models;
using Riok.Mapperly.Abstractions;

namespace HomeInventory.Infrastructure.Persistence.Mapping;

[Mapper]
internal sealed partial class ProductMapper : IPersistentMapper<ProductModel, Product, ProductId>
{
    public partial ProductModel ToPersistent(Product entity);

    public ProductModel ToPersistent(Product entity, ProductModel existing)
    {
        existing.Name = entity.Name;
        return existing;
    }

    public partial IQueryable<Product> FromPersistent(IQueryable<ProductModel> queryable);
}
