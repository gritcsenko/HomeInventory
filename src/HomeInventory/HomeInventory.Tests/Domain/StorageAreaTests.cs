using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.Errors;
using HomeInventory.Domain.StorageManagement.Events;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public sealed class StorageAreaTests() : BaseTest<StorageAreaTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void Add_Should_AddProductWithAmount()
    {
        Given
            .New<Product>(out var productVar)
            .New<Amount>(out var amountVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, productVar, amountVar, (sut, product, amount) => sut.Add(IdSuppliers.Ulid, DateTime, product, amount));

        then
            .Result(static actual => actual.Should().BeSuccess())
            .EnsureThat(sutVar, productVar, amountVar, static (sut, product, amount) => sut.Products.Should().Contain(new ProductAmount(product, amount)));
    }

    [Fact]
    public void Add_Should_AddEvent()
    {
        Given
            .New<Product>(out var productVar)
            .New<Amount>(out var amountVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, productVar, amountVar, (sut, product, amount) => sut.Add(IdSuppliers.Ulid, DateTime, product, amount));

        then
            .EnsureThat(sutVar, productVar, (sut, product) =>
            {
                var domainEvent = sut.GetDomainEvents().Should().ContainSingle()
                    .Which.Should().BeOfType<ProductAddedDomainEvent>().Subject;
                domainEvent.StorageAreaId.Should().Be(sut.Id);
                domainEvent.Product.Should().Be(product);
                domainEvent.CreatedOn.Should().Be(DateTime.GetUtcNow());
            });
    }

    [Fact]
    public void Add_Should_ReturnError_WhenProductIsInArea()
    {
        Given
            .New<Product>(out var productVar)
            .New<Amount>(out var amountVar)
            .SutWith(out var sutVar, productVar);

        var then = When
            .Invoked(sutVar, productVar, amountVar, (sut, product, amount) => sut.Add(IdSuppliers.Ulid, DateTime, product, amount));

        then
            .Result(productVar, static (actual, product) => actual.Should().BeFailure().Which.Should().Be(new DuplicateProductError(product)))
            .EnsureThat(sutVar, static sut => sut.Products.Should().ContainSingle())
            .EnsureThat(sutVar, static sut => sut.GetDomainEvents().Should().BeEmpty());
    }

    [Theory]
    [InlineData(nameof(AmountUnit.Kelvin))]
    [InlineData(nameof(AmountUnit.Celsius))]
    public void Add_Should_ReturnError_WhenAmountIsTemperature(string unit)
    {
        Given
            .New<Product>(out var productVar)
            .New(out var amountVar, () => new Amount(1M, AmountUnit.Parse(unit)))
            .Sut(out var sutVar)
            .New(out var expectedVar, sutVar, static sut => sut.Products.ToArray());

        var then = When
            .Invoked(sutVar, productVar, amountVar, (sut, product, amount) => sut.Add(IdSuppliers.Ulid, DateTime, product, amount));

        then
            .Result(amountVar, static (actual, amount) => actual.Should().BeFailure().Which.Should().BeOfType<ValidationError>().Which.Value.Should().Be(amount))
            .EnsureThat(sutVar, expectedVar, static (sut, expected) => sut.Products.Should().Equal(expected))
            .EnsureThat(sutVar, static sut => sut.GetDomainEvents().Should().BeEmpty());
    }

    [Fact]
    public void Remove_Should_RemoveProduct()
    {
        Given
            .New<Product>(out var productVar)
            .SutWith(out var sutVar, productVar);

        var then = When
            .Invoked(sutVar, productVar, (sut, product) => sut.Remove(IdSuppliers.Ulid, DateTime, product));

        then
            .Result(static actual => actual.Should().BeSuccess())
            .EnsureThat(sutVar, static sut => sut.Products.Should().BeEmpty());
    }

    [Fact]
    public void Remove_Should_AddEvent()
    {
        Given
            .New<Product>(out var productVar)
            .SutWith(out var sutVar, productVar);

        var then = When
            .Invoked(sutVar, productVar, (sut, product) => sut.Remove(IdSuppliers.Ulid, DateTime, product));

        then
            .EnsureThat(sutVar, productVar, (sut, product) =>
            {
                var domainEvent = sut.GetDomainEvents().Should().ContainSingle()
                    .Which.Should().BeOfType<ProductRemovedDomainEvent>().Subject;
                domainEvent.StorageAreaId.Should().Be(sut.Id);
                domainEvent.Product.Should().Be(product);
                domainEvent.CreatedOn.Should().Be(DateTime.GetUtcNow());
            });
    }

    [Fact]
    public void Remove_Should_ReturnError_WhenProductIsNotInArea()
    {
        Given
            .New<Product>(out var productVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, productVar, (sut, product) => sut.Remove(IdSuppliers.Ulid, DateTime, product));

        then
            .Result(productVar, static (actual, product) => actual.Should().BeFailure().Which.Should().BeOfType<NotFoundError>().Which.Message.Should().Contain(product.Name))
            .EnsureThat(sutVar, static sut => sut.GetDomainEvents().Should().BeEmpty());
    }

    [Fact]
    public void Products_Should_BeReadOnly()
    {
        Given
            .New<Product>(out var productVar)
            .SutWith(out var sutVar, productVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Products);

        then
            .Result(static actual => actual.Should().BeAssignableTo<ICollection<ProductAmount>>().Which.IsReadOnly.Should().BeTrue());
    }
}

public sealed class StorageAreaTestsGivenContext : GivenContext<StorageAreaTestsGivenContext, StorageArea>
{
    public StorageAreaTestsGivenContext(BaseTest test)
        : base(test) =>
        Customize<StorageAreaCustomization>();

    public StorageAreaTestsGivenContext SutWith(out IVariable<StorageArea> sut, IVariable<Product> product) =>
        New(out sut, product, p => new StorageArea(Create<StorageAreaId>()) { Name = Create<StorageAreaName>(), Products = [new(p, Create<Amount>())] });

    protected override StorageArea CreateSut() => Create<StorageArea>();
}
