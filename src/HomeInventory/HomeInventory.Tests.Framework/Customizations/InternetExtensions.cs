using Bogus.DataSets;

namespace HomeInventory.Tests.Framework.Customizations;

internal static class InternetExtensions
{
    /// <summary>
    /// Generates an email address of a made-up person. The domain is reserved for examples, so it never belongs to anyone.
    /// </summary>
    public static string UniqueEmail(this Internet internet, string uniqueSuffix) =>
        internet.Email(provider: "example.com", uniqueSuffix: uniqueSuffix);
}
