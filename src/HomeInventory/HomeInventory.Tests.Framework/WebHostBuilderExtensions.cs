using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;

namespace HomeInventory.Tests.Framework;

public static class WebHostBuilderExtensions
{
    extension(IWebHostBuilder builder)
    {
        /// <summary>
        /// Sets the key for tokens, because the API does not start without one.
        /// </summary>
        public IWebHostBuilder UseRandomJwtSecret() =>
            builder.UseSetting("JwtOptions:Secret", RandomNumberGenerator.GetHexString(64));
    }
}
