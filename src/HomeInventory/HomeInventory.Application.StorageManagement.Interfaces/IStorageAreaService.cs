using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Application.StorageManagement.Interfaces.Commands;
using HomeInventory.Application.StorageManagement.Interfaces.Queries;

namespace HomeInventory.Application.StorageManagement.Interfaces;

public interface IStorageAreaService
{
    Task<IQueryResult<AreasResult>> GetAllAsync(AllAreasQuery query, CancellationToken cancellationToken = default);

    Task<IQueryResult<AreaProductsResult>> GetProductsAsync(AreaProductsQuery query, CancellationToken cancellationToken = default);

    Task<Result<None>> PutProductAsync(PutProductCommand command, CancellationToken cancellationToken = default);
}
