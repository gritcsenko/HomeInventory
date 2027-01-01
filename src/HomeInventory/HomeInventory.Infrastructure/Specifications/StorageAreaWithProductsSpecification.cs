using Ardalis.Specification;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Persistence.Models;

namespace HomeInventory.Infrastructure.Specifications;

internal sealed class StorageAreaWithProductsSpecification : Specification<StorageAreaModel>, ISingleResultSpecification<StorageAreaModel>
{
    public StorageAreaWithProductsSpecification(StorageAreaId id) =>
        Query
            .Where(x => x.Id.Equals(id))
            .Include(static x => x.Products);
}
