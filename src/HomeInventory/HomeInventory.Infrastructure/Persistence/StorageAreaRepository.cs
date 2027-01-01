using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.Persistence;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Infrastructure.Persistence;

internal sealed class StorageAreaRepository(IDatabaseContext context, IEventsPersistenceService eventsPersistenceService, StorageAreaMapper mapper) : IStorageAreaRepository
{
    private readonly IDatabaseContext _context = context;
    private readonly IEventsPersistenceService _eventsPersistenceService = eventsPersistenceService;
    private readonly StorageAreaMapper _mapper = mapper;

    public async Task AddAsync(StorageArea area, CancellationToken cancellationToken = default)
    {
        _context.GetDbSet<StorageAreaModel>().Add(_mapper.ToPersistent(area));
        await _eventsPersistenceService.SaveEventsAsync(area, cancellationToken);
    }

    public IAsyncEnumerable<StorageArea> GetAllAsync() =>
        _mapper.FromPersistent(_context.GetDbSet<StorageAreaModel>()).AsAsyncEnumerable();
}
