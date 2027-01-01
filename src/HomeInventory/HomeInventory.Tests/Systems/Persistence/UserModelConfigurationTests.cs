using HomeInventory.Infrastructure.UserManagement.Models;
using HomeInventory.Infrastructure.UserManagement.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class UserModelConfigurationTests() : BaseTest<UserModelConfigurationTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void UserModel_Should_HavePrimaryKey()
    {
        Given
            .New<ModelBuilder>(out var builderVar, static () => new())
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, builderVar, static (sut, builder) => builder.ApplyConfiguration(sut));

        then
            .Result(static actual =>
            {
                var type = actual.FinalizeModel().FindRuntimeEntityType(typeof(UserModel));
                type.Should().NotBeNull();
                var primaryKey = type.FindPrimaryKey();
                primaryKey.Should().NotBeNull();
                primaryKey.Properties.Should().ContainSingle(static x => x.Name == nameof(UserModel.Id));
            });
    }
}

public sealed class UserModelConfigurationTestsGivenContext(BaseTest test) : GivenContext<UserModelConfigurationTestsGivenContext>(test)
{
    internal UserModelConfigurationTestsGivenContext Sut(out IVariable<UserModelConfiguration> sut) => New(out sut, static () => new());
}
