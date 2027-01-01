using HomeInventory.Domain.Entities;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class ProductStorageTests : BaseTest
{
    private readonly DbContextOptions<DatabaseContext> _options = DbContextFactory.CreateInMemoryOptions<DatabaseContext>();

    public ProductStorageTests()
    {
        Fixture.CustomizeId<ProductId>();
        Fixture.Customize(new AmountCustomization());
    }

    [Fact]
    public async Task Product_Should_BeReadBack_AsItWasSaved()
    {
        var expected = Fixture.Create<Product>();
        var sut = new ProductMapper(new(new AmountFactory()));
        await SaveAsync(sut.ToPersistent(expected));
        var saved = await ReadAsync();

        var actual = sut.FromPersistent(saved);

        using var scope = new AssertionScope();
        actual.Id.Should().Be(expected.Id);
        actual.Name.Should().Be(expected.Name);
        actual.Amount.Should().Be(expected.Amount);
    }

    private async Task SaveAsync(ProductModel model)
    {
        await using var context = CreateContext();
        context.GetDbSet<ProductModel>().Add(model);
        await context.SaveChangesAsync(Cancellation.Token);
    }

    private async Task<ProductModel> ReadAsync()
    {
        await using var context = CreateContext();
        return await context.GetDbSet<ProductModel>().SingleAsync(Cancellation.Token);
    }

    private DatabaseContext CreateContext() => DbContextFactory.Default.CreateInMemory(DateTime, _options);
}
