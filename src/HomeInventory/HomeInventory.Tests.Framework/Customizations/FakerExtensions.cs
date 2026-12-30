using Bogus;

namespace HomeInventory.Tests.Framework.Customizations;

internal static class FakerExtensions
{
    /// <summary>
    /// Creates a faker that takes its seed from the <see cref="Random"/> of the fixture.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA5394:Do not use insecure randomness", Justification = "Test data must be repeatable")]
    public static Faker CreateFaker(this IFixture fixture) =>
        new() { Random = new(fixture.Create<Random>().Next()) };

    /// <summary>
    /// Generates an email address of a made-up person. The top-level domain <c>.example</c> is reserved, so the address never belongs to anyone.
    /// </summary>
    public static string UniqueEmail(this Faker faker, string uniqueSuffix) =>
        faker.Internet.Email(provider: $"{faker.Internet.DomainWord()}.example", uniqueSuffix: uniqueSuffix);
}
