using HomeInventory.Tests.Framework.Http;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal abstract class ApiDriver(HttpClient client)
{
    private readonly HttpClient _client = client;

    protected ApiRequest CreateRequest(IEnumerable<string> route) => _client.Request(route);
}
