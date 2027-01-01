using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Persistence;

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
    public async Task AddAsync_Should_SaveEvents()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .EventsPersistence(out var eventsPersistenceVar)
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar, areaVar, static (sut, area, t) => sut.AddAsync(area, t));

        then
            .Ensure(eventsPersistenceVar, areaVar, static (eventsPersistence, area) => eventsPersistence.ReceivedCalls().Should().ContainSingle().Which.GetArguments().Should().HaveElementAt(0, area));
    }
}

public sealed class StorageAreaRepositoryTestsGivenContext : BaseRepositoryTestGivenContext<StorageAreaRepositoryTestsGivenContext>
{
    public StorageAreaRepositoryTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<StorageAreaId>();

    internal StorageAreaRepositoryTestsGivenContext Sut(out IVariable<StorageAreaRepository> sut) =>
        New(out sut, () => new(Context, PersistenceService, new()));

    internal StorageAreaRepositoryTestsGivenContext EventsPersistence(out IVariable<IEventsPersistenceService> eventsPersistence) =>
        New(out eventsPersistence, () => PersistenceService);

    internal async Task SaveAsync(IVariable<StorageAreaRepository> sut, params IEnumerable<IVariable<StorageArea>> areas)
    {
        var repository = GetValue(sut);
        foreach (var area in areas.Select(GetValue))
        {
            await repository.AddAsync(area, Cancellation.Token);
        }

        await Context.SaveChangesAsync(Cancellation.Token);
    }
}
