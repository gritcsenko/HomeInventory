using System.Runtime.CompilerServices;
using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Infrastructure.StorageManagement;
using HomeInventory.Tests.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class StorageAreaRepositoryTests() : BaseTest<StorageAreaRepositoryTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task GetAllAsync_Should_ReturnSavedAreasWithProducts()
    {
        await Given
            .New<StorageArea>(out var fridgeVar)
            .New<StorageArea>(out var pantryVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, fridgeVar, pantryVar);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.GetAllAsync().ToArrayAsync(t).AsTask());

        then
            .Result(fridgeVar, pantryVar, static (actual, fridge, pantry) => actual.Should().BeEquivalentTo([fridge, pantry], static o => o.ComparingByMembers<StorageArea>()));
    }

    [Fact]
    public async Task GetAllAsync_Should_ReturnNothing_WhenNoAreaSaved()
    {
        Given
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.GetAllAsync().ToArrayAsync(t).AsTask());

        then
            .Result(static actual => actual.Should().BeEmpty());
    }

    [Fact]
    public async Task FindByIdAsync_Should_ReturnSavedAreaWithProducts()
    {
        await Given
            .New<StorageArea>(out var fridgeVar)
            .New<StorageArea>(out var pantryVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, fridgeVar, pantryVar);

        var then = await When
            .InvokedAsync(sutVar, fridgeVar, static (sut, fridge, t) => sut.FindByIdAsync(fridge.Id, t));

        then
            .Result(fridgeVar, static (actual, fridge) => actual.Should().BeSome().Which.Should().BeEquivalentTo(fridge, static o => o.ComparingByMembers<StorageArea>()));
    }

    [Fact]
    public async Task FindByIdAsync_Should_ReturnNone_WhenAreaIsNotSaved()
    {
        Given
            .New<StorageAreaId>(out var idVar)
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar, idVar, static (sut, id, t) => sut.FindByIdAsync(id, t));

        then
            .Result(static actual => actual.Should().BeNone());
    }

    [Fact]
    public async Task UpdateAsync_Should_SaveAddedProduct()
    {
        await Given
            .New<StorageArea>(out var areaVar)
            .New<ProductAmount>(out var addedVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, areaVar);
        await Given
            .WithProduct(out var changedVar, areaVar, addedVar)
            .UpdateAsync(sutVar, changedVar);

        var then = await When
            .InvokedAsync(sutVar, areaVar, static (sut, area, t) => sut.FindByIdAsync(area.Id, t));

        then
            .Result(changedVar, static (actual, changed) => actual.Should().BeSome().Which.Products.Should().BeEquivalentTo(changed.Products));
    }

    [Fact]
    public async Task UpdateAsync_Should_SaveChangedName()
    {
        await Given
            .New<StorageArea>(out var areaVar)
            .New<StorageAreaName>(out var nameVar)
            .WithName(out var changedVar, areaVar, nameVar)
            .Sut(out var sutVar)
            .AnotherSut(out var anotherSutVar)
            .SaveAsync(sutVar, areaVar);
        await Given
            .UpdateAsync(sutVar, changedVar);

        var then = await When
            .InvokedAsync(anotherSutVar[0], static (sut, t) => sut.GetAllAsync().ToArrayAsync(t).AsTask());

        then
            .Result(nameVar, static (actual, name) => actual.Should().ContainSingle().Which.Name.Should().Be(name));
    }

    [Fact]
    public async Task UpdateAsync_Should_RemoveProduct()
    {
        await Given
            .New<StorageArea>(out var changedVar)
            .New<ProductAmount>(out var removedVar)
            .WithProduct(out var areaVar, changedVar, removedVar)
            .Sut(out var sutVar)
            .AnotherSut(out var anotherSutVar)
            .SaveAsync(sutVar, areaVar);
        await Given
            .UpdateAsync(sutVar, changedVar);

        var then = await When
            .InvokedAsync(anotherSutVar[0], static (sut, t) => sut.GetAllAsync().ToArrayAsync(t).AsTask());

        then
            .Result(changedVar, static (actual, changed) => actual.Should().ContainSingle().Which.Products.Should().BeEquivalentTo(changed.Products));
    }

    [Fact]
    public async Task UpdateAsync_Should_KeepProduct_WhenAnotherUserPutItMeanwhile()
    {
        await Given
            .New<StorageArea>(out var areaVar)
            .New<ProductAmount>(out var productVar)
            .New<ProductAmount>(out var anotherProductVar)
            .Sut(out var sutVar)
            .AnotherSut(out var anotherSutVar)
            .SaveAsync(sutVar, areaVar);
        await Given
            .WithProduct(out var changedVar, areaVar, productVar)
            .WithProduct(out var changedByAnotherVar, areaVar, anotherProductVar)
            .UpdateByAnotherAsync(anotherSutVar, changedByAnotherVar);
        await Given
            .UpdateAsync(sutVar, changedVar);

        var then = await When
            .InvokedAsync(anotherSutVar[0], static (sut, t) => sut.GetAllAsync().ToArrayAsync(t).AsTask());

        then
            .Result(productVar, anotherProductVar, static (actual, product, anotherProduct) => actual.Should().ContainSingle().Which.Products.Should().Contain([product, anotherProduct]));
    }

    [Fact]
    public async Task UpdateAsync_Should_SaveChangedAmount()
    {
        await Given
            .New<StorageArea>(out var generatedAreaVar)
            .New<ProductAmount>(out var productVar)
            .New<Amount>(out var amountVar)
            .WithProduct(out var areaVar, generatedAreaVar, productVar)
            .WithAmount(out var changedVar, areaVar, productVar, amountVar)
            .Sut(out var sutVar)
            .AnotherSut(out var anotherSutVar)
            .SaveAsync(sutVar, areaVar);
        await Given
            .UpdateAsync(sutVar, changedVar);

        var then = await When
            .InvokedAsync(anotherSutVar[0], static (sut, t) => sut.GetAllAsync().ToArrayAsync(t).AsTask());

        then
            .Result(changedVar, static (actual, changed) => actual.Should().ContainSingle().Which.Products.Should().BeEquivalentTo(changed.Products));
    }

    [Fact]
    public async Task UpdateAsync_Should_KeepAmount_WhenAnotherUserChangedItMeanwhile()
    {
        await Given
            .New<StorageArea>(out var generatedAreaVar)
            .New<ProductAmount>(out var productVar)
            .New<ProductAmount>(out var anotherProductVar)
            .New<Amount>(out var amountVar)
            .WithProduct(out var areaVar, generatedAreaVar, productVar)
            .Sut(out var sutVar)
            .AnotherSut(out var anotherSutVar)
            .SaveAsync(sutVar, areaVar);
        await Given
            .WithProduct(out var changedVar, areaVar, anotherProductVar)
            .WithAmount(out var changedByAnotherVar, areaVar, productVar, amountVar)
            .UpdateByAnotherAsync(anotherSutVar, changedByAnotherVar);
        await Given
            .UpdateAsync(sutVar, changedVar);

        var then = await When
            .InvokedAsync(anotherSutVar[0], static (sut, t) => sut.GetAllAsync().ToArrayAsync(t).AsTask());

        then
            .Result(changedByAnotherVar, anotherProductVar, static (actual, changedByAnother, anotherProduct) => actual.Should().ContainSingle().Which.Products.Should().BeEquivalentTo([.. changedByAnother.Products, anotherProduct]));
    }

    [Fact]
    public async Task UpdateAsync_Should_Throw_WhenAreaWasNotRead()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .Sut(out var sutVar);

        var then = When
            .Caught(sutVar, areaVar, static (sut, area, t) => sut.UpdateAsync(area, t));

        await then
            .ExceptionAsync<InvalidOperationException>(static actual => actual.Which.Message.Should().Contain("was not read from this repository"));
    }

    [Fact]
    public async Task UpdateAsync_Should_SaveEvents()
    {
        await Given
            .New<StorageArea>(out var areaVar)
            .EventsPersistence(out var eventsPersistenceVar)
            .Sut(out var sutVar)
            .SaveAsync(sutVar, areaVar);
        Given
            .NoEventsSavedYet();

        var then = await When
            .InvokedAsync(sutVar, areaVar, static (sut, area, t) => sut.UpdateAsync(area, t));

        then
            .EnsureThat(eventsPersistenceVar, areaVar, static (eventsPersistence, area) => eventsPersistence.ReceivedCalls().Should().ContainSingle().Which.GetArguments().Should().HaveElementAt(0, area));
    }

    [Fact]
    public async Task AddAsync_Should_SaveEvents()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .EventsPersistence(out var eventsPersistenceVar)
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar, areaVar, static (sut, area, t) => sut.AddAsync(area, t));

        then
            .EnsureThat(eventsPersistenceVar, areaVar, static (eventsPersistence, area) => eventsPersistence.ReceivedCalls().Should().ContainSingle().Which.GetArguments().Should().HaveElementAt(0, area));
    }
}

public sealed class StorageAreaRepositoryTestsGivenContext : BaseRepositoryTestGivenContext<StorageAreaRepositoryTestsGivenContext>
{
    private readonly Lazy<DatabaseContext> _lazyAnotherContext;

    public StorageAreaRepositoryTestsGivenContext(BaseTest test)
        : base(test)
    {
        Customize<StorageAreaCustomization>();
        _lazyAnotherContext = new(() => DbContextFactory.Default.CreateInMemory(DateTime, (DbContextOptions<DatabaseContext>)Context.GetService<IDbContextOptions>()));
        test.AddAsyncDisposable(_lazyAnotherContext.ToDisposable().ToAsyncDisposable());
    }

    internal StorageAreaRepositoryTestsGivenContext Sut(out IVariable<StorageAreaRepository> sut) =>
        New(out sut, () => CreateSut(Context));

    internal StorageAreaRepositoryTestsGivenContext AnotherSut(out IVariable<StorageAreaRepository> anotherSut) =>
        New(out anotherSut, () => CreateSut(_lazyAnotherContext.Value));

    internal StorageAreaRepositoryTestsGivenContext EventsPersistence(out IVariable<IEventsPersistenceService> eventsPersistence) =>
        New(out eventsPersistence, () => PersistenceService);

    internal StorageAreaRepositoryTestsGivenContext WithName(out IVariable<StorageArea> changed, IVariable<StorageArea> area, IVariable<StorageAreaName> areaName, [CallerArgumentExpression(nameof(changed))] string? name = null) =>
        New(out changed, area, areaName, static (a, n) => new StorageArea(a.Id) { Name = n, Products = a.Products }, name: name);

    internal StorageAreaRepositoryTestsGivenContext WithProduct(out IVariable<StorageArea> changed, IVariable<StorageArea> area, IVariable<ProductAmount> product, [CallerArgumentExpression(nameof(changed))] string? name = null) =>
        New(out changed, area, product, static (a, p) => new StorageArea(a.Id) { Name = a.Name, Products = [.. a.Products, p] }, name: name);

    internal StorageAreaRepositoryTestsGivenContext WithAmount(out IVariable<StorageArea> changed, IVariable<StorageArea> area, IVariable<ProductAmount> product, IVariable<Amount> amount, [CallerArgumentExpression(nameof(changed))] string? name = null) =>
        New(out changed, area, product, amount, static (a, p, newAmount) => new StorageArea(a.Id) { Name = a.Name, Products = [.. a.Products.Where(x => x != p), new ProductAmount(p.Product, newAmount)] }, name: name);

    internal void NoEventsSavedYet() => PersistenceService.ClearReceivedCalls();

    internal async Task SaveAsync(IVariable<StorageAreaRepository> sut, params IEnumerable<IVariable<StorageArea>> areas)
    {
        var repository = GetValue(sut);
        foreach (var area in areas.Select(GetValue))
        {
            await repository.AddAsync(area, Cancellation.Token);
        }

        await Context.SaveChangesAsync(Cancellation.Token);
    }

    internal async Task UpdateAsync(IVariable<StorageAreaRepository> sut, IVariable<StorageArea> area) =>
        await UpdateAsync(sut, area, Context);

    internal async Task UpdateByAnotherAsync(IVariable<StorageAreaRepository> sut, IVariable<StorageArea> area)
    {
        await GetValue(sut).FindByIdAsync(GetValue(area).Id, Cancellation.Token);
        await UpdateAsync(sut, area, _lazyAnotherContext.Value);
    }

    private async Task UpdateAsync(IVariable<StorageAreaRepository> sut, IVariable<StorageArea> area, DatabaseContext context)
    {
        await GetValue(sut).UpdateAsync(GetValue(area), Cancellation.Token);
        await context.SaveChangesAsync(Cancellation.Token);
        context.ChangeTracker.Clear();
    }

    private StorageAreaRepository CreateSut(DatabaseContext context) =>
        new(context, SpecificationEvaluator.Default, PersistenceService, new(new(new AmountFactory())));
}
