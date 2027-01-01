using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.Errors;
using HomeInventory.Domain.Events;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public sealed class StorageAreaTests() : BaseTest<StorageAreaTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void Add_Should_AddProduct()
    {
        Given
            .New<Product>(out var productVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, productVar, (sut, product) => sut.Add(IdSuppliers.Ulid, DateTime, product));

        then
            .Result(static actual => actual.Should().BeNone())
            .Ensure(sutVar, productVar, static (sut, product) => sut.Products.Should().Contain(product));
    }

    [Fact]
    public void Add_Should_AddEvent()
    {
        Given
            .New<Product>(out var productVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, productVar, (sut, product) => sut.Add(IdSuppliers.Ulid, DateTime, product));

        then
            .Ensure(sutVar, productVar, (sut, product) =>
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
            .SutWith(out var sutVar, productVar);

        var then = When
            .Invoked(sutVar, productVar, (sut, product) => sut.Add(IdSuppliers.Ulid, DateTime, product));

        then
            .Result(productVar, static (actual, product) => actual.Should().BeSome().Which.Should().Be(new DuplicateProductError(product)))
            .Ensure(sutVar, static sut => sut.Products.Should().ContainSingle())
            .Ensure(sutVar, static sut => sut.GetDomainEvents().Should().BeEmpty());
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
            .Result(static actual => actual.Should().BeNone())
            .Ensure(sutVar, static sut => sut.Products.Should().BeEmpty());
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
            .Ensure(sutVar, productVar, (sut, product) =>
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
            .Result(productVar, static (actual, product) => actual.Should().BeSome().Which.Should().BeOfType<NotFoundError>().Which.Message.Should().Contain(product.Name))
            .Ensure(sutVar, static sut => sut.GetDomainEvents().Should().BeEmpty());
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
            .Result(static actual => actual.Should().BeAssignableTo<ICollection<Product>>().Which.IsReadOnly.Should().BeTrue());
    }
}

public sealed class StorageAreaTestsGivenContext : GivenContext<StorageAreaTestsGivenContext, StorageArea>
{
    public StorageAreaTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<StorageAreaId>();

    public StorageAreaTestsGivenContext SutWith(out IVariable<StorageArea> sut, IVariable<Product> product) =>
        New(out sut, product, p => new StorageArea(Create<StorageAreaId>()) { Name = Create<StorageAreaName>(), Products = [p] });

    protected override StorageArea CreateSut() => Create<StorageArea>();
}
