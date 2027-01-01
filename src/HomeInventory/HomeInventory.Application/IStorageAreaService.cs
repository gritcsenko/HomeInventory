using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Application.Queries;

namespace HomeInventory.Application;

public interface IStorageAreaService
{
    Task<IQueryResult<AreasResult>> GetAllAsync(AllAreasQuery query, CancellationToken cancellationToken = default);
}
