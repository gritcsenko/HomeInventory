using HomeInventory.Domain.Entities;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class ProductStorageTests() : BaseTest<ProductStorageTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void Product_Should_BeReadBack_AsItWasSaved()
    {
        Given
            .New<Product>(out var productVar)
            .Sut(out var sutVar)
            .Saved(out var savedVar, sutVar, productVar);

        var then = When
            .Invoked(sutVar, savedVar, static (sut, saved) => sut.FromPersistent(saved));

        then
            .Result(productVar, static (actual, expected) =>
            {
                actual.Id.Should().Be(expected.Id);
                actual.Name.Should().Be(expected.Name);
            });
    }
}

public sealed class ProductStorageTestsGivenContext : GivenContext<ProductStorageTestsGivenContext>
{
    private readonly DbContextOptions<DatabaseContext> _options = DbContextFactory.CreateInMemoryOptions<DatabaseContext>();
    private readonly TimeProvider _timeProvider = new FixedTimeProvider(TimeProvider.System);

    public ProductStorageTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<ProductId>();

    internal ProductStorageTestsGivenContext Sut(out IVariable<ProductMapper> sut) => New(out sut, static () => new());

    internal ProductStorageTestsGivenContext Saved(out IVariable<ProductModel> saved, IVariable<ProductMapper> mapper, IVariable<Product> product) =>
        New(out saved, mapper, product, (m, p) =>
        {
            Save(m.ToPersistent(p));
            return Read();
        });

    private void Save(ProductModel model)
    {
        using var context = CreateContext();
        context.GetDbSet<ProductModel>().Add(model);
        context.SaveChanges();
    }

    private ProductModel Read()
    {
        using var context = CreateContext();
        return context.GetDbSet<ProductModel>().Single();
    }

    private DatabaseContext CreateContext() => DbContextFactory.Default.CreateInMemory(_timeProvider, _options);
}
