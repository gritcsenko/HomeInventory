using HomeInventory.Contracts;
using HomeInventory.Tests.Framework.Http;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal sealed class AuthenticationApiDriver(HttpClient client) : ApiDriver(client, AuthenticationRoutes.Base), IAuthenticationApiDriver
{
    public async ValueTask<LoginResponse> LoginAsync(LoginRequest requestBody, CancellationToken cancellationToken) =>
        await CreateRequest(AuthenticationRoutes.LogIn)
            .PostJsonAsync(requestBody, cancellationToken)
            .ReceiveJson<LoginResponse>(cancellationToken);
}
