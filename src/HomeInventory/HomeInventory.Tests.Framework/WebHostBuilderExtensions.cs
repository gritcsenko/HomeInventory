using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;

namespace HomeInventory.Tests.Framework;

public static class WebHostBuilderExtensions
{
    /// <summary>
    /// Sets the key for tokens, because the API does not start without one.
    /// </summary>
    public static IWebHostBuilder UseRandomJwtSecret(this IWebHostBuilder builder) =>
        builder.UseSetting("JwtOptions:Secret", RandomNumberGenerator.GetHexString(64));
}
