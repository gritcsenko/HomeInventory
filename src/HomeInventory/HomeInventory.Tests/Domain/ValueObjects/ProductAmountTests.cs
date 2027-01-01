using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Domain.ValueObjects;

[UnitTest]
public sealed class ProductAmountTests() : BaseValueObjectTests<ProductAmountTestsGivenContext, ProductAmount, Product, Amount>(static t => new(t))
{
    [Fact]
    public void Product_Should_ReturnProduct()
    {
        Given
            .New<Product>(out var productVar)
            .New<Amount>(out var amountVar)
            .Sut(out var sutVar, productVar, amountVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Product);

        then
            .Result(productVar, static (actual, product) => actual.Should().Be(product));
    }

    [Fact]
    public void Amount_Should_ReturnAmount()
    {
        Given
            .New<Product>(out var productVar)
            .New<Amount>(out var amountVar)
            .Sut(out var sutVar, productVar, amountVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Amount);

        then
            .Result(amountVar, static (actual, amount) => actual.Should().Be(amount));
    }
}

public sealed class ProductAmountTestsGivenContext : GivenContext<ProductAmountTestsGivenContext, ProductAmount, Product, Amount>
{
    public ProductAmountTestsGivenContext(BaseTest test)
        : base(test) =>
        Customize<AmountCustomization>();

    protected override ProductAmount CreateSut(Product arg1, Amount arg2) => new(arg1, arg2);
}
