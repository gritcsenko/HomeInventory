using HomeInventory.Contracts;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Tests.Framework.Http;

namespace HomeInventory.Tests.Integration;

internal static class HttpClientExtensions
{
    public static async Task<string> LogInAsync(this HttpClient client, RegisterRequest user, CancellationToken cancellationToken)
    {
        using var registered = await client.Request(ApiRoutes.Register).PostJsonAsync(user, cancellationToken);
        var body = await client.Request(ApiRoutes.LogIn)
            .PostJsonAsync(new LoginRequest(user.Email, user.Password), cancellationToken)
            .ReceiveJson<LoginResponse>(cancellationToken);
        return body.Token;
    }
}
