using HomeInventory.Infrastructure.StorageManagement.Models;
using HomeInventory.Infrastructure.StorageManagement.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class ProductAmountModelConfigurationTests() : BaseTest<ProductAmountModelConfigurationTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void ProductAmountModel_Should_HavePrimaryKey()
    {
        Given
            .New<ModelBuilder>(out var builderVar, static () => new())
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, builderVar, static (sut, builder) => builder.ApplyConfiguration(sut));

        then
            .Result(static actual =>
            {
                var type = actual.FinalizeModel().FindRuntimeEntityType(typeof(ProductAmountModel));
                type.Should().NotBeNull();
                var primaryKey = type.FindPrimaryKey();
                primaryKey.Should().NotBeNull();
                primaryKey.Properties.Select(static x => x.Name).Should().Equal(ProductAmountModelConfiguration.StorageAreaId, nameof(ProductAmountModel.ProductName));
            });
    }
}

public sealed class ProductAmountModelConfigurationTestsGivenContext(BaseTest test) : GivenContext<ProductAmountModelConfigurationTestsGivenContext>(test)
{
    internal ProductAmountModelConfigurationTestsGivenContext Sut(out IVariable<ProductAmountModelConfiguration> sut) => New(out sut, static () => new());
}
