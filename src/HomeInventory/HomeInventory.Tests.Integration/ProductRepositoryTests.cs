using System.Diagnostics.CodeAnalysis;
using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.Persistence;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.ValueObjects;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class ProductRepositoryTests : BaseTest<ProductRepositoryTestsGivenContext>
{
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();

    public ProductRepositoryTests()
        : base(static t => new(t)) =>
        AddAsyncDisposable(_appFactory);

    [Fact]
    public async Task SavedProduct_Should_BeReadInAnotherScope()
    {
        Given
            .New<Product>(out var productVar)
            .New(out var servicesVar, () => _appFactory.Services);

        var then = await When
            .InvokedAsync(servicesVar, productVar, static async (services, product, t) =>
            {
                await using var scope = services.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<IProductRepository>().AddAsync(product, t);
                return await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(t);
            });

        then
            .Ensure(servicesVar, productVar, static (services, expected) =>
            {
                using var scope = services.CreateScope();
                scope.ServiceProvider.GetRequiredService<IProductRepository>().GetAllAsync().ToBlockingEnumerable()
                    .Should().ContainSingle(x => x.Id == expected.Id)
                    .Which.Name.Should().Be(expected.Name);
            });
    }
}

public sealed class ProductRepositoryTestsGivenContext : GivenContext<ProductRepositoryTestsGivenContext>
{
    public ProductRepositoryTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<ProductId>();
}
