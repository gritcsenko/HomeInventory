namespace HomeInventory.Tests.Framework.Http;

public static class ApiResponseExtensions
{
    public static async Task<TBody> ReceiveJson<TBody>(this Task<ApiResponse> response, CancellationToken cancellationToken)
        where TBody : notnull
    {
        using var received = await response;
        return await received.GetJsonAsync<TBody>(cancellationToken);
    }
}
