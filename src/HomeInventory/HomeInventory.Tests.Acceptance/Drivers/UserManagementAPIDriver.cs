using HomeInventory.Contracts.UserManagement;
using HomeInventory.Tests.Framework.Http;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal sealed class UserManagementApiDriver(HttpClient client) : IUserManagementApiDriver
{
    private readonly HttpClient _client = client;

    public async ValueTask<RegisterResponse> RegisterAsync(RegisterRequest requestBody, CancellationToken cancellationToken) =>
        await _client.Request(ApiRoutes.Register)
            .PostJsonAsync(requestBody, cancellationToken)
            .ReceiveJson<RegisterResponse>(cancellationToken);
}
