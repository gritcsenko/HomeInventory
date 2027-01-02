using HomeInventory.Contracts.StorageManagement;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal interface IAreaApiDriver
{
    ValueTask<IEnumerable<AreaResponse>> GetAllAsync(string token, CancellationToken cancellationToken);

    ValueTask<IEnumerable<AreaProductResponse>> GetProductsAsync(string token, string areaId, CancellationToken cancellationToken);

    ValueTask PutProductAsync(string token, string areaId, PutProductRequest requestBody, CancellationToken cancellationToken);
}
