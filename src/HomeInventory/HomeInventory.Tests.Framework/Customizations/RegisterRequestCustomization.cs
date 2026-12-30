using Bogus;
using HomeInventory.Contracts.UserManagement;

namespace HomeInventory.Tests.Framework.Customizations;

internal class RegisterRequestCustomization : ICustomization
{
    private readonly Faker _faker = new();

    public void Customize(IFixture fixture) =>
        fixture.Customize<RegisterRequest>(c => c
            .With(r => r.Email, () => _faker.UniqueEmail(fixture.Create<string>())));
}
