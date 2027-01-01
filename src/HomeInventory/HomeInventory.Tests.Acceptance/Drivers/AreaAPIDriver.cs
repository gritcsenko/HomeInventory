using HomeInventory.Contracts;
using HomeInventory.Tests.Framework.Http;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal sealed class AreaApiDriver(HttpClient client) : ApiDriver(client, AreaRoutes.Base), IAreaApiDriver
{
    public async ValueTask<IEnumerable<AreaResponse>> GetAllAsync(string token, CancellationToken cancellationToken) =>
        await CreateRequest()
            .WithOAuthBearerToken(token)
            .GetAsync(cancellationToken)
            .ReceiveJson<IEnumerable<AreaResponse>>(cancellationToken);
}
