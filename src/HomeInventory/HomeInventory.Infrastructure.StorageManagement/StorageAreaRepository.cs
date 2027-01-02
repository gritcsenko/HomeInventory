using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.StorageManagement.Models;
using HomeInventory.Infrastructure.StorageManagement.Specifications;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Infrastructure.StorageManagement;

internal sealed class StorageAreaRepository(IDatabaseContext context, ISpecificationEvaluator evaluator, IEventsPersistenceService eventsPersistenceService, StorageAreaMapper mapper) : IStorageAreaRepository
{
    private readonly IDatabaseContext _context = context;
    private readonly ISpecificationEvaluator _evaluator = evaluator;
    private readonly IEventsPersistenceService _eventsPersistenceService = eventsPersistenceService;
    private readonly StorageAreaMapper _mapper = mapper;

    public async Task AddAsync(StorageArea area, CancellationToken cancellationToken = default)
    {
        _context.GetDbSet<StorageAreaModel>().Add(_mapper.ToPersistent(area));
        await _eventsPersistenceService.SaveEventsAsync(area, cancellationToken);
    }

    public async Task UpdateAsync(StorageArea area, CancellationToken cancellationToken = default)
    {
        var existing = _context.FindTracked<StorageAreaModel>(m => m.Id.Equals(area.Id))
            .ThrowIfNone(() => new InvalidOperationException($"Storage area {area.Id} was not read from this repository"));
        var changed = _mapper.ToPersistent(area, existing);
        _context.SetValues(existing, changed);
        RemoveMissingProducts(existing.Products, changed.Products);
        PutProducts(existing.Products, changed.Products);
        await _eventsPersistenceService.SaveEventsAsync(area, cancellationToken);
    }

    public IAsyncEnumerable<StorageArea> GetAllAsync() =>
        _mapper.FromPersistent(_context.GetDbSet<StorageAreaModel>()).AsAsyncEnumerable();

    public async Task<Optional<StorageArea>> FindByIdAsync(StorageAreaId id, CancellationToken cancellationToken = default)
    {
        var area = await Query(new StorageAreaWithProductsSpecification(id)).FirstOrDefaultAsync(cancellationToken);
        return area.NoneIfNull().Select(_mapper.FromPersistent);
    }

    private static void RemoveMissingProducts(ICollection<ProductAmountModel> existing, IEnumerable<ProductAmountModel> changed)
    {
        var missing = existing.ExceptBy(changed.Select(static p => p.ProductName), static p => p.ProductName).ToArray();
        missing.ForEach(p => existing.Remove(p));
    }

    private void PutProducts(ICollection<ProductAmountModel> existing, IEnumerable<ProductAmountModel> changed) =>
        changed.ForEach(product => existing
            .Where(p => p.ProductName == product.ProductName)
            .ToOptional()
            .Match(
                onSome: p => _context.SetValues(p.Amount, product.Amount),
                onNone: () => existing.Add(product)));

    private IQueryable<StorageAreaModel> Query(ISpecification<StorageAreaModel> specification) =>
        _context.GetDbSet<StorageAreaModel>().WithSpecification(specification, _evaluator);
}
