using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Tests.Framework.Http;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal sealed class AreaApiDriver(HttpClient client) : ApiDriver(client, AreaRoutes.Base), IAreaApiDriver
{
    public async ValueTask<IEnumerable<AreaResponse>> GetAllAsync(string token, CancellationToken cancellationToken) =>
        await CreateRequest()
            .WithOAuthBearerToken(token)
            .GetAsync(cancellationToken)
            .ReceiveJson<IEnumerable<AreaResponse>>(cancellationToken);

    public async ValueTask<IEnumerable<AreaProductResponse>> GetProductsAsync(string token, string areaId, CancellationToken cancellationToken) =>
        await CreateRequest(areaId, AreaRoutes.Products)
            .WithOAuthBearerToken(token)
            .GetAsync(cancellationToken)
            .ReceiveJson<IEnumerable<AreaProductResponse>>(cancellationToken);

    public async ValueTask PutProductAsync(string token, string areaId, PutProductRequest requestBody, CancellationToken cancellationToken)
    {
        using var response = await CreateRequest(areaId, AreaRoutes.Products)
            .WithOAuthBearerToken(token)
            .PostJsonAsync(requestBody, cancellationToken);
    }
}
