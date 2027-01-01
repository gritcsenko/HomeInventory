using Bogus;

namespace HomeInventory.Tests.Framework.Customizations;

internal static class FakerExtensions
{
    /// <summary>
    /// Generates an email address of a made-up person. The top-level domain <c>.example</c> is reserved, so the address never belongs to anyone.
    /// </summary>
    public static string UniqueEmail(this Faker faker, string uniqueSuffix) =>
        faker.Internet.Email(provider: $"{faker.Internet.DomainWord()}.example", uniqueSuffix: uniqueSuffix);
}
