using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Infrastructure.Persistence.Models;
using HomeInventory.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class ProductRepositoryTests() : BaseTest<ProductRepositoryTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task AddAsync_Should_SaveProduct()
    {
        Given
            .New<Product>(out var productVar)
            .Database(out var databaseVar)
            .Sut(out var sutVar, databaseVar);

        var then = await When
            .InvokedAsync(sutVar, productVar, databaseVar, static async (sut, product, database, t) =>
            {
                await sut.AddAsync(product, t);
                return await database.SaveChangesAsync(t);
            });

        then
            .Ensure(productVar, expected =>
            {
                var saved = Given.ReadSaved();
                saved.Id.Should().Be(expected.Id);
                saved.Name.Should().Be(expected.Name);
            });
    }

    [Fact]
    public async Task GetAllAsync_Should_ReturnSavedProduct()
    {
        await Given
            .New<Product>(out var productVar)
            .Database(out var databaseVar)
            .Sut(out var sutVar, databaseVar)
            .SaveAsync(sutVar, databaseVar, productVar);

        var then = await When
            .InvokedAsync(sutVar[0], static async (sut, t) => await sut.GetAllAsync(t).ToArrayAsync(t));

        then
            .Result(productVar, static (actual, expected) =>
            {
                var product = actual.Should().ContainSingle().Which;
                product.Id.Should().Be(expected.Id);
                product.Name.Should().Be(expected.Name);
            });
    }

    [Fact]
    public async Task UpdateAsync_Should_SaveNewName()
    {
        await Given
            .New<Product>(out var productVar)
            .Renamed(out var renamedVar, productVar)
            .Database(out var databaseVar)
            .Sut(out var sutVar, databaseVar)
            .SaveAsync(sutVar, databaseVar, productVar);

        var then = await When
            .InvokedAsync(sutVar, renamedVar, databaseVar, static async (sut, renamed, database, t) =>
            {
                await sut.UpdateAsync(renamed, t);
                return await database.SaveChangesAsync(t);
            });

        then
            .Ensure(renamedVar, expected => Given.ReadSaved().Name.Should().Be(expected.Name));
    }
}

public sealed class ProductRepositoryTestsGivenContext : GivenContext<ProductRepositoryTestsGivenContext>
{
    private readonly DbContextOptions<DatabaseContext> _options = DbContextFactory.CreateInMemoryOptions<DatabaseContext>();
    private readonly DatabaseContext _database;

    public ProductRepositoryTestsGivenContext(BaseTest test)
        : base(test)
    {
        test.Fixture.CustomizeId<ProductId>();
        _database = CreateContext();
        test.AddAsyncDisposable(_database);
    }

    internal ProductRepositoryTestsGivenContext Database(out IVariable<DatabaseContext> database) => New(out database, () => _database);

    internal ProductRepositoryTestsGivenContext Sut(out IVariable<ProductRepository> sut, IVariable<DatabaseContext> database) =>
        New(out sut, database, static context => new(context, SpecificationEvaluator.Default, new EventsPersistenceService(context), new()));

    public ProductRepositoryTestsGivenContext Renamed(out IVariable<Product> renamed, IVariable<Product> product) =>
        New(out renamed, product, value => new(value.Id) { Name = Create<string>() });

    internal async Task SaveAsync(IVariable<ProductRepository> repository, IVariable<DatabaseContext> database, IVariable<Product> product)
    {
        await GetValue(repository).AddAsync(GetValue(product), Cancellation.Token);
        await GetValue(database).SaveChangesAsync(Cancellation.Token);
    }

    internal ProductModel ReadSaved()
    {
        using var context = CreateContext();
        return context.GetDbSet<ProductModel>().Single();
    }

    private DatabaseContext CreateContext() => DbContextFactory.Default.CreateInMemory(DateTime, _options);
}
