using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Domain.ValueObjects;

[UnitTest]
public sealed class ProductTests() : BaseTest<ProductTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void Equals_Should_ReturnTrue_When_NamesAreSame()
    {
        Given
            .New<string>(out var nameVar)
            .Sut(out var sutVar, nameVar)
            .Sut(out var otherVar, nameVar);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut.Equals(other));

        then
            .Result(static actual => actual.Should().BeTrue());
    }

    [Fact]
    public void Equals_Should_ReturnFalse_When_NamesDiffer()
    {
        Given
            .New<string>(out var nameVar)
            .New<string>(out var otherNameVar)
            .Sut(out var sutVar, nameVar)
            .Sut(out var otherVar, otherNameVar);

        var then = When
            .Invoked(sutVar, otherVar, static (sut, other) => sut.Equals(other));

        then
            .Result(static actual => actual.Should().BeFalse());
    }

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
