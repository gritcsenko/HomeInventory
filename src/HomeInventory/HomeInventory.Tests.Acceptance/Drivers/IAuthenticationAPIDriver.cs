using HomeInventory.Contracts;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal interface IAuthenticationApiDriver
{
    ValueTask<LoginResponse> LoginAsync(LoginRequest requestBody, CancellationToken cancellationToken);
}
