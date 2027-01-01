using HomeInventory.Application;
using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.Persistence;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Systems.Services;

[UnitTest]
public sealed class StorageAreaServiceTests() : BaseTest<StorageAreaServiceTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task GetAllAsync_Should_ReturnAreasOfRepository()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .Sut(out var sutVar, areaVar);

        var then = await When
            .InvokedAsync(sutVar[0], static (sut, t) => sut.GetAllAsync(new(), t));

        then
            .Result(areaVar, static (actual, area) => actual.Should().BeSuccess().Which.Areas.Should().ContainSingle().Which.Should().BeSameAs(area));
    }
}

public sealed class StorageAreaServiceTestsGivenContext : GivenContext<StorageAreaServiceTestsGivenContext>
{
    private readonly ScopeAccessor _scopeAccessor = new(new ScopeContainer(new ScopeFactory()));
    private readonly IStorageAreaRepository _repository = Substitute.For<IStorageAreaRepository>();

    public StorageAreaServiceTestsGivenContext(BaseTest test)
        : base(test)
    {
        test.Fixture.CustomizeId<StorageAreaId>();
        test.AddAsyncDisposable(_scopeAccessor.GetScope<IStorageAreaRepository>().Set(_repository).ToAsyncDisposable());
    }

    internal StorageAreaServiceTestsGivenContext Sut(out IVariable<StorageAreaService> sut, IVariable<StorageArea> area) =>
        New(out sut, area, a =>
        {
            _repository.GetAllAsync().Returns(new[] { a }.ToAsyncEnumerable());
            return new(_scopeAccessor);
        });
}
