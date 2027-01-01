using HomeInventory.Application.Commands;
using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Application.Queries;

namespace HomeInventory.Application;

public interface IStorageAreaService
{
    Task<IQueryResult<AreasResult>> GetAllAsync(AllAreasQuery query, CancellationToken cancellationToken = default);

    Task<IQueryResult<AreaProductsResult>> GetProductsAsync(AreaProductsQuery query, CancellationToken cancellationToken = default);

    Task<Result<None>> PutProductAsync(PutProductCommand command, CancellationToken cancellationToken = default);
}
