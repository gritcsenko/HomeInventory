using HomeInventory.Infrastructure.Persistence.Models;
using HomeInventory.Infrastructure.Persistence.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class ProductModelConfigurationTests() : BaseTest<ProductModelConfigurationTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void ProductModel_Should_HavePrimaryKey()
    {
        Given
            .New<ModelBuilder>(out var builderVar, static () => new())
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, builderVar, static (sut, builder) => builder.ApplyConfiguration(sut));

        then
            .Result(static actual =>
            {
                var type = actual.FinalizeModel().FindRuntimeEntityType(typeof(ProductModel));
                type.Should().NotBeNull();
                var primaryKey = type.FindPrimaryKey();
                primaryKey.Should().NotBeNull();
                primaryKey.Properties.Should().ContainSingle(static x => x.Name == nameof(ProductModel.Id));
            });
    }

    [Fact]
    public void ProductModel_Should_BeStoredInProductsTable()
    {
        Given
            .New<ModelBuilder>(out var builderVar, static () => new())
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, builderVar, static (sut, builder) => builder.ApplyConfiguration(sut));

        then
            .Result(static actual =>
            {
                var type = actual.FinalizeModel().FindRuntimeEntityType(typeof(ProductModel));
                type.Should().NotBeNull();
                type.GetTableName().Should().Be("Products");
            });
    }
}

public sealed class ProductModelConfigurationTestsGivenContext(BaseTest test) : GivenContext<ProductModelConfigurationTestsGivenContext>(test)
{
    internal ProductModelConfigurationTestsGivenContext Sut(out IVariable<ProductModelConfiguration> sut) => New(out sut, static () => new());
}
