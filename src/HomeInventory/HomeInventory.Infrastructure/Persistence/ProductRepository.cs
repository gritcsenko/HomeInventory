using Ardalis.Specification;
using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.Persistence;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models;

namespace HomeInventory.Infrastructure.Persistence;

internal sealed class ProductRepository(IDatabaseContext context, ISpecificationEvaluator evaluator, IEventsPersistenceService eventsPersistenceService, ProductMapper mapper)
    : Repository<ProductModel, Product, ProductId>(context, evaluator, eventsPersistenceService, mapper), IProductRepository
{
}
