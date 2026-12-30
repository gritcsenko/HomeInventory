using HomeInventory.Contracts.UserManagement;

namespace HomeInventory.Tests.Framework.Customizations;

internal class RegisterRequestCustomization : ICustomization
{
    public void Customize(IFixture fixture)
    {
        var faker = fixture.CreateFaker();
        fixture.Customize<RegisterRequest>(c => c
            .With(r => r.Email, () => faker.UniqueEmail(fixture.Create<string>())));
    }
}
