using HomeInventory.Application.StorageManagement;
using HomeInventory.Application.StorageManagement.Interfaces.Commands;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.Errors;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Tests.Domain;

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

    [Fact]
    public async Task GetProductsAsync_Should_ReturnProductsOfArea()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .Sut(out var sutVar, areaVar);

        var then = await When
            .InvokedAsync(sutVar, areaVar, static (sut, area, t) => sut.GetProductsAsync(new(area.Id), t));

        then
            .Result(areaVar, static (actual, area) => actual.Should().BeSuccess().Which.Products.Should().Equal(area.Products));
    }

    [Fact]
    public async Task GetProductsAsync_Should_ReturnError_WhenAreaDoesNotExist()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .New<StorageAreaId>(out var unknownIdVar)
            .Sut(out var sutVar, areaVar);

        var then = await When
            .InvokedAsync(sutVar, unknownIdVar, static (sut, unknownId, t) => sut.GetProductsAsync(new(unknownId), t));

        then
            .Result(unknownIdVar, static (actual, unknownId) => actual.Should().BeFail().Which.Should().BeOfType<NotFoundError>().Which.Message.Should().Contain(unknownId.ToString()));
    }

    [Fact]
    public async Task PutProductAsync_Should_SaveAreaWithProduct()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .New<ProductAmount>(out var productVar)
            .Command(out var commandVar, areaVar, productVar)
            .Repository(out var repositoryVar)
            .UnitOfWork(out var unitOfWorkVar)
            .Sut(out var sutVar, areaVar);

        var then = await When
            .InvokedAsync(sutVar, commandVar, static (sut, command, t) => sut.PutProductAsync(command, t));

        then
            .Result(static actual => actual.Should().BeSuccess())
            .Ensure(areaVar, productVar, static (area, product) => area.Products.Should().Contain(product))
            .Ensure(repositoryVar, unitOfWorkVar, areaVar, (repository, unitOfWork, area) =>
                Received.InOrder(() =>
                {
                    repository.UpdateAsync(area, Cancellation.Token);
                    unitOfWork.SaveChangesAsync(Cancellation.Token);
                }));
    }

    [Fact]
    public async Task PutProductAsync_Should_ReturnError_WhenAreaDoesNotExist()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .New<StorageArea>(out var unknownVar)
            .New<ProductAmount>(out var productVar)
            .Command(out var commandVar, unknownVar, productVar)
            .UnitOfWork(out var unitOfWorkVar)
            .Sut(out var sutVar, areaVar);

        var then = await When
            .InvokedAsync(sutVar, commandVar, static (sut, command, t) => sut.PutProductAsync(command, t));

        then
            .Result(unknownVar, static (actual, unknown) => actual.Should().BeFailure().Which.Should().BeOfType<NotFoundError>().Which.Message.Should().Contain(unknown.Id.ToString()))
            .Ensure(unitOfWorkVar, static unitOfWork => unitOfWork.ReceivedCalls().Should().BeEmpty());
    }

    [Fact]
    public async Task PutProductAsync_Should_ReturnError_WhenProductIsInArea()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .New(out var productVar, areaVar, static area => area.Products.First())
            .Command(out var commandVar, areaVar, productVar)
            .UnitOfWork(out var unitOfWorkVar)
            .Sut(out var sutVar, areaVar);

        var then = await When
            .InvokedAsync(sutVar, commandVar, static (sut, command, t) => sut.PutProductAsync(command, t));

        then
            .Result(productVar, static (actual, product) => actual.Should().BeFailure().Which.Should().Be(new DuplicateProductError(product.Product)))
            .Ensure(unitOfWorkVar, static unitOfWork => unitOfWork.ReceivedCalls().Should().BeEmpty());
    }

    [Fact]
    public async Task PutProductAsync_Should_ReturnError_WhenUnitIsUnknown()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .New<PutProductCommand>(out var commandVar)
            .UnitOfWork(out var unitOfWorkVar)
            .Sut(out var sutVar, areaVar);

        var then = await When
            .InvokedAsync(sutVar, commandVar, static (sut, command, t) => sut.PutProductAsync(command, t));

        then
            .Result(commandVar, static (actual, command) => actual.Should().BeFailure().Which.Should().BeOfType<ValidationError>().Which.Value.Should().Be(command.Unit))
            .Ensure(unitOfWorkVar, static unitOfWork => unitOfWork.ReceivedCalls().Should().BeEmpty());
    }

    [Theory]
    [InlineData(nameof(AmountUnit.Kelvin))]
    [InlineData(nameof(AmountUnit.Celsius))]
    public async Task PutProductAsync_Should_ReturnError_WhenUnitMeasuresTemperature(string unit)
    {
        Given
            .New<StorageArea>(out var areaVar)
            .New<Product>(out var productVar)
            .New(out var commandVar, areaVar, productVar, (area, product) => new PutProductCommand(area.Id, product, 1M, unit))
            .UnitOfWork(out var unitOfWorkVar)
            .Sut(out var sutVar, areaVar);

        var then = await When
            .InvokedAsync(sutVar, commandVar, static (sut, command, t) => sut.PutProductAsync(command, t));

        then
            .Result(actual => actual.Should().BeFailure().Which.Should().BeOfType<ValidationError>().Which.Value.Should().Be(unit))
            .Ensure(unitOfWorkVar, static unitOfWork => unitOfWork.ReceivedCalls().Should().BeEmpty());
    }

    [Fact]
    public async Task PutProductAsync_Should_ReturnError_WhenAmountDoesNotFitUnit()
    {
        Given
            .New<StorageArea>(out var areaVar)
            .New<Product>(out var productVar)
            .New(out var commandVar, areaVar, productVar, static (area, product) => new PutProductCommand(area.Id, product, 0.5M, AmountUnit.Piece.Name))
            .UnitOfWork(out var unitOfWorkVar)
            .Sut(out var sutVar, areaVar);

        var then = await When
            .InvokedAsync(sutVar, commandVar, static (sut, command, t) => sut.PutProductAsync(command, t));

        then
            .Result(static actual => actual.Should().BeFailure().Which.Should().BeOfType<ValidationError>())
            .Ensure(unitOfWorkVar, static unitOfWork => unitOfWork.ReceivedCalls().Should().BeEmpty());
    }
}

public sealed class StorageAreaServiceTestsGivenContext : GivenContext<StorageAreaServiceTestsGivenContext>
{
    private readonly ScopeAccessor _scopeAccessor = new(new ScopeContainer(new ScopeFactory()));
    private readonly IStorageAreaRepository _repository = Substitute.For<IStorageAreaRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public StorageAreaServiceTestsGivenContext(BaseTest test)
        : base(test)
    {
        Customize<StorageAreaCustomization>();
        test.AddAsyncDisposable(_scopeAccessor.GetScope<IStorageAreaRepository>().Set(_repository).ToAsyncDisposable());
        test.AddAsyncDisposable(_scopeAccessor.GetScope<IUnitOfWork>().Set(_unitOfWork).ToAsyncDisposable());
    }

    public StorageAreaServiceTestsGivenContext Command(out IVariable<PutProductCommand> command, IVariable<StorageArea> area, IVariable<ProductAmount> product) =>
        New(out command, area, product, static (a, p) => new(a.Id, p.Product, p.Amount.Value, p.Amount.Unit.Name));

    public StorageAreaServiceTestsGivenContext Repository(out IVariable<IStorageAreaRepository> repository) =>
        New(out repository, () => _repository);

    public StorageAreaServiceTestsGivenContext UnitOfWork(out IVariable<IUnitOfWork> unitOfWork) =>
        New(out unitOfWork, () => _unitOfWork);

    internal StorageAreaServiceTestsGivenContext Sut(out IVariable<StorageAreaService> sut, IVariable<StorageArea> area) =>
        New(out sut, area, a =>
        {
            _repository.GetAllAsync().Returns(new[] { a }.ToAsyncEnumerable());
            _repository.FindByIdAsync(Arg.Any<StorageAreaId>(), Cancellation.Token).Returns(None.Default);
            _repository.FindByIdAsync(a.Id, Cancellation.Token).Returns(a);
            return new(_scopeAccessor, new AmountFactory(), DateTime, IdSuppliers.Ulid);
        });
}
