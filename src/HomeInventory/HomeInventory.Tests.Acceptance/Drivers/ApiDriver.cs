using HomeInventory.Tests.Framework.Http;
using HomeInventory.Web.Framework;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal abstract class ApiDriver(HttpClient client, params IEnumerable<string> basePath)
{
    private readonly ApiRequest _baseRequest = client.Request(ApiCarterModule.GetFullPath(basePath));

    protected ApiRequest CreateRequest(params IEnumerable<string> path) => _baseRequest.AppendPathSegments(path);
}
