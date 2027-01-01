using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Application.Queries;
using HomeInventory.Domain.Persistence;

namespace HomeInventory.Application;

internal sealed class StorageAreaService(IScopeAccessor scopeAccessor) : IStorageAreaService
{
    private readonly IScopeAccessor _scopeAccessor = scopeAccessor;

    public async Task<IQueryResult<AreasResult>> GetAllAsync(AllAreasQuery query, CancellationToken cancellationToken = default)
    {
        var repository = _scopeAccessor.GetRequiredContext<IStorageAreaRepository>();
        var areas = await repository.GetAllAsync().ToArrayAsync(cancellationToken);
        return QueryResult.From(new AreasResult(areas));
    }
}
