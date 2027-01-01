using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.Persistence;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models;
using HomeInventory.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Infrastructure.Persistence;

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
        _mapper.ToPersistent(area, existing);
        await _eventsPersistenceService.SaveEventsAsync(area, cancellationToken);
    }

    public IAsyncEnumerable<StorageArea> GetAllAsync() =>
        _mapper.FromPersistent(_context.GetDbSet<StorageAreaModel>()).AsAsyncEnumerable();

    public async Task<Optional<StorageArea>> FindByIdAsync(StorageAreaId id, CancellationToken cancellationToken = default)
    {
        var area = await Query(new StorageAreaWithProductsSpecification(id)).FirstOrDefaultAsync(cancellationToken);
        return area.NoneIfNull().Select(_mapper.FromPersistent);
    }

    private IQueryable<StorageAreaModel> Query(ISpecification<StorageAreaModel> specification) =>
        _context.GetDbSet<StorageAreaModel>().WithSpecification(specification, _evaluator);
}
