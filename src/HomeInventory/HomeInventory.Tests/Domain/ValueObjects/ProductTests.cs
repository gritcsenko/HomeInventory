using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Tests.Domain.ValueObjects;

[UnitTest]
public sealed class ProductTests() : BaseValueObjectTests<ProductTestsGivenContext, Product, string>(static t => new(t))
{
    [Fact]
    public void Name_Should_ReturnName()
    {
        Given
            .New<string>(out var nameVar)
            .Sut(out var sutVar, nameVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Name);

        then
            .Result(nameVar, static (actual, name) => actual.Should().Be(name));
    }
}

public sealed class ProductTestsGivenContext(BaseTest test) : GivenContext<ProductTestsGivenContext, Product, string>(test)
{
    protected override Product CreateSut(string arg) => new(arg);
}
