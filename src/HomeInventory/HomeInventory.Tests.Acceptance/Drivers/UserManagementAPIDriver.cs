using HomeInventory.Contracts.UserManagement;
using HomeInventory.Tests.Framework.Http;
using Xunit;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal sealed class UserManagementApiDriver(HttpClient client) : ApiDriver(client, "api", "users", "manage"), IUserManagementApiDriver
{
    public async ValueTask<RegisterResponse> RegisterAsync(RegisterRequest requestBody) =>
        await CreateRequest("register")
            .PostJsonAsync(requestBody, TestContext.Current.CancellationToken)
            .ReceiveJson<RegisterResponse>(TestContext.Current.CancellationToken);
}
