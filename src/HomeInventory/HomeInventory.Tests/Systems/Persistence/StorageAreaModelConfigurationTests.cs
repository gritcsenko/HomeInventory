using HomeInventory.Infrastructure.StorageManagement.Models;
using HomeInventory.Infrastructure.StorageManagement.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class StorageAreaModelConfigurationTests() : BaseTest<StorageAreaModelConfigurationTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void StorageAreaModel_Should_HavePrimaryKey()
    {
        Given
            .New<ModelBuilder>(out var builderVar, static () => new())
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, builderVar, static (sut, builder) => builder.ApplyConfiguration(sut));

        then
            .Result(static actual =>
            {
                var type = actual.FinalizeModel().FindRuntimeEntityType(typeof(StorageAreaModel));
                type.Should().NotBeNull();
                var primaryKey = type.FindPrimaryKey();
                primaryKey.Should().NotBeNull();
                primaryKey.Properties.Should().ContainSingle(static x => x.Name == nameof(StorageAreaModel.Id));
            });
    }
}

public sealed class StorageAreaModelConfigurationTestsGivenContext(BaseTest test) : GivenContext<StorageAreaModelConfigurationTestsGivenContext>(test)
{
    internal StorageAreaModelConfigurationTestsGivenContext Sut(out IVariable<StorageAreaModelConfiguration> sut) => New(out sut, static () => new());
}
