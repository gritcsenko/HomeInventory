using HomeInventory.Infrastructure.Persistence.Models;
using HomeInventory.Infrastructure.Persistence.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class ProductModelConfigurationTests : BaseTest
{
    [Fact]
    public void ProductModel_Should_HavePrimaryKey()
    {
        var sut = CreateSut();
        var builder = new ModelBuilder();

        builder.ApplyConfiguration(sut);

        var model = builder.FinalizeModel();
        var type = model.FindRuntimeEntityType(typeof(ProductModel));
        type.Should().NotBeNull();
        var primaryKey = type.FindPrimaryKey();
        primaryKey.Should().NotBeNull();
        primaryKey.Properties.Should().ContainSingle(static x => x.Name == nameof(ProductModel.Id));
    }

    [Fact]
    public void ProductModel_Should_BeStoredInProductsTable()
    {
        var sut = CreateSut();
        var builder = new ModelBuilder();

        builder.ApplyConfiguration(sut);

        var model = builder.FinalizeModel();
        var type = model.FindRuntimeEntityType(typeof(ProductModel));
        type.Should().NotBeNull();
        type.GetTableName().Should().Be("Products");
    }

    private static ProductModelConfiguration CreateSut() => new();
}
