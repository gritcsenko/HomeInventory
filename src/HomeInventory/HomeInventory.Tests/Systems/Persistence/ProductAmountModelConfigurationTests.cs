using HomeInventory.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class ProductAmountModelConfigurationTests : BaseDatabaseContextTest
{
    [Fact]
    public void ProductAmountModel_Should_ShareTableWithProductModel()
    {
        var product = Context.GetDbSet<ProductModel>().EntityType;
        var amount = Context.GetDbSet<ProductAmountModel>().EntityType;

        var actual = amount.GetTableName();

        actual.Should().Be("Products").And.Be(product.GetTableName());
    }

    [Theory]
    [InlineData(nameof(ProductAmountModel.Value), "Amount")]
    [InlineData(nameof(ProductAmountModel.UnitName), "Unit")]
    public void ProductAmountModel_Should_HaveColumn(string propertyName, string expected)
    {
        var property = Context.GetDbSet<ProductAmountModel>().EntityType.GetProperty(propertyName);

        var actual = property.GetColumnName();

        actual.Should().Be(expected);
    }
}
