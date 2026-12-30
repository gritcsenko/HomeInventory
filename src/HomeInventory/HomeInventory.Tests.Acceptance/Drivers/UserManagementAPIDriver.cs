using HomeInventory.Contracts.UserManagement;
using HomeInventory.Tests.Framework.Http;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal sealed class UserManagementApiDriver(HttpClient client) : ApiDriver(client, ApiRoutes.UserManagement), IUserManagementApiDriver
{
    public async ValueTask<RegisterResponse> RegisterAsync(RegisterRequest requestBody, CancellationToken cancellationToken) =>
        await CreateRequest(ApiRoutes.RegisterSegment)
            .PostJsonAsync(requestBody, cancellationToken)
            .ReceiveJson<RegisterResponse>(cancellationToken);
}
