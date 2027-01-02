using Ardalis.Specification;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Infrastructure.StorageManagement.Models;

namespace HomeInventory.Infrastructure.StorageManagement.Specifications;

internal sealed class StorageAreaWithProductsSpecification : Specification<StorageAreaModel>, ISingleResultSpecification<StorageAreaModel>
{
    public StorageAreaWithProductsSpecification(StorageAreaId id) =>
        Query
            .Where(x => x.Id.Equals(id))
            .Include(static x => x.Products);
}
