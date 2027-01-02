using HomeInventory.Infrastructure.Framework.Models.Configuration;
using HomeInventory.Infrastructure.UserManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class EntityTypeBuilderExtensionsTests() : BaseTest<EntityTypeBuilderExtensionsTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void HasId_Should_MakeConvertedPropertyPrimaryKey()
    {
        Given
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, static sut => sut.HasId(static x => x.Id));

        then
            .Result(static actual =>
            {
                actual.Metadata.IsPrimaryKey().Should().BeTrue();
                var property = actual.Metadata.Properties.Should().ContainSingle().Subject;
                property.Name.Should().Be(nameof(UserModel.Id));
                property.GetValueConverter().Should().BeAssignableTo<ValueConverter>()
                    .Which.ProviderClrType.Should().Be<Ulid>();
            });
    }
}

public sealed class EntityTypeBuilderExtensionsTestsGivenContext(BaseTest test) : GivenContext<EntityTypeBuilderExtensionsTestsGivenContext>(test)
{
    internal EntityTypeBuilderExtensionsTestsGivenContext Sut(out IVariable<EntityTypeBuilder<UserModel>> sut) => New(out sut, static () => new ModelBuilder().Entity<UserModel>());
}
