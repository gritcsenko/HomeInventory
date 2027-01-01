using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.Primitives;

namespace HomeInventory.Domain.Persistence;

public interface IProductRepository : IRepository<Product>
{
}
