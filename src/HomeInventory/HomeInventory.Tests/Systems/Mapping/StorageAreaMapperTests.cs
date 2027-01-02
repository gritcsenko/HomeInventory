using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.StorageManagement.Models;
using HomeInventory.Tests.Domain;
using HomeInventory.Tests.Systems.Persistence;

namespace HomeInventory.Tests.Systems.Mapping;

[UnitTest]
public sealed class StorageAreaMapperTests() : BaseTest<StorageAreaMapperTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void ToPersistent_Should_CreateModel()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, areaVar, static (sut, area) => sut.ToPersistent(area));

        then
            .Result(areaVar, static (actual, area) =>
            {
                actual.Id.Should().Be(area.Id);
                actual.Name.Should().Be(area.Name.Value);
                actual.Products.Select(static m => (m.ProductName, m.Amount.Value, m.Amount.UnitName)).Should().Equal(area.Products.Select(static p => (p.Product.Name, p.Amount.Value, p.Amount.Unit.Name)));
            });
    }

    [Fact]
    public void ToPersistent_Should_UpdateExistingModel()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .New<StorageAreaModel>(out var existingVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, areaVar, existingVar, static (sut, area, existing) => sut.ToPersistent(area, existing));

        then
            .Result(areaVar, existingVar, static (actual, area, existing) =>
            {
                actual.Should().BeSameAs(existing);
                actual.Name.Should().Be(area.Name.Value);
                actual.Products.Select(static m => (m.ProductName, m.Amount.Value, m.Amount.UnitName)).Should().Equal(area.Products.Select(static p => (p.Product.Name, p.Amount.Value, p.Amount.Unit.Name)));
            });
    }

    [Fact]
    public void ToPersistent_Should_KeepModelsOfProductsThatStay()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .Sut(out var sutVar)
            .Persistent(out var existingVar, sutVar, areaVar)
            .New(out var expectedVar, existingVar, static existing => existing.Products.ToArray());

        var then = When
            .Invoked(sutVar, areaVar, existingVar, static (sut, area, existing) => sut.ToPersistent(area, existing));

        then
            .Result(expectedVar, static (actual, expected) => actual.Products.Should().Equal(expected, ReferenceEquals));
    }

    [Fact]
    public void FromPersistent_Should_CreateArea()
    {
        Given
            .New<StorageAreaModel>(out var modelVar)
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, modelVar, static (sut, model) => sut.FromPersistent(new[] { model }.AsQueryable()).ToArray());

        then
            .Result(modelVar, static (actual, model) =>
            {
                var area = actual.Should().ContainSingle().Subject;
                area.Id.Should().Be(model.Id);
                area.Name.Value.Should().Be(model.Name);
                area.Products.Select(static p => (p.Product.Name, p.Amount.Value, p.Amount.Unit.Name)).Should().Equal(model.Products.Select(static m => (m.ProductName, m.Amount.Value, m.Amount.UnitName)));
                area.GetDomainEvents().Should().BeEmpty();
            });
    }
}

public sealed class StorageAreaMapperTestsGivenContext : GivenContext<StorageAreaMapperTestsGivenContext>
{
    public StorageAreaMapperTestsGivenContext(BaseTest test)
        : base(test) =>
        Customize<StorageAreaCustomization>()
            .Customize<AmountModelCustomization>();

    internal StorageAreaMapperTestsGivenContext Sut(out IVariable<StorageAreaMapper> sut) => New(out sut, static () => new(new(new AmountFactory())));

    internal StorageAreaMapperTestsGivenContext Persistent(out IVariable<StorageAreaModel> model, IVariable<StorageAreaMapper> sut, IVariable<StorageArea> area) =>
        New(out model, sut, area, static (s, a) => s.ToPersistent(a));
}
