using HomeInventory.Contracts.UserManagement;
using HomeInventory.Tests.Framework.Http;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal sealed class UserManagementApiDriver(HttpClient client) : ApiDriver(client, Routes.Base), IUserManagementApiDriver
{
    public async ValueTask<RegisterResponse> RegisterAsync(RegisterRequest requestBody, CancellationToken cancellationToken) =>
        await CreateRequest(Routes.Register)
            .PostJsonAsync(requestBody, cancellationToken)
            .ReceiveJson<RegisterResponse>(cancellationToken);
}
