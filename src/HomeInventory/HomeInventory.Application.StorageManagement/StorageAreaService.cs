using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Application.StorageManagement.Interfaces;
using HomeInventory.Application.StorageManagement.Interfaces.Commands;
using HomeInventory.Application.StorageManagement.Interfaces.Queries;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Application.StorageManagement;

internal sealed class StorageAreaService(IScopeAccessor scopeAccessor, IAmountFactory amountFactory, TimeProvider timeProvider, IIdSupplier<Ulid> eventIdSupplier) : IStorageAreaService
{
    private readonly IScopeAccessor _scopeAccessor = scopeAccessor;
    private readonly IAmountFactory _amountFactory = amountFactory;
    private readonly TimeProvider _timeProvider = timeProvider;
    private readonly IIdSupplier<Ulid> _eventIdSupplier = eventIdSupplier;

    public async Task<IQueryResult<AreasResult>> GetAllAsync(AllAreasQuery query, CancellationToken cancellationToken = default)
    {
        var repository = _scopeAccessor.GetRequiredContext<IStorageAreaRepository>();
        var areas = await repository.GetAllAsync().ToArrayAsync(cancellationToken);
        return QueryResult.From(new AreasResult(areas));
    }

    public async Task<IQueryResult<AreaProductsResult>> GetProductsAsync(AreaProductsQuery query, CancellationToken cancellationToken = default)
    {
        var area = await FindAreaAsync(query.AreaId, cancellationToken);
        return QueryResult.From(area.Select(static a => new AreaProductsResult(a.Products)));
    }

    public async Task<Result<None>> PutProductAsync(PutProductCommand command, CancellationToken cancellationToken = default)
    {
        if (!CreateAmount(command).IsSuccess(out var amount, out var amountError))
        {
            return amountError;
        }

        var result = await FindAreaAsync(command.AreaId, cancellationToken);
        if (!result.IsSuccess(out var area, out var areaError))
        {
            return areaError;
        }

        if (area.Add(_eventIdSupplier, _timeProvider, command.Product, amount).IsSome(out var productError))
        {
            return productError;
        }

        await SaveAsync(area, cancellationToken);
        return None.Default;
    }

    private Result<Amount> CreateAmount(PutProductCommand command) =>
        AmountUnit.TryParse(command.Unit)
            .Where(static unit => unit.Measurement != MeasurementType.Temperature)
            .Select(unit => _amountFactory.Create(command.Amount, unit))
            .ErrorIfNone(() => new ValidationError($"{command.Unit} is not a unit for products", command.Unit));

    private async Task<Result<StorageArea>> FindAreaAsync(StorageAreaId id, CancellationToken cancellationToken)
    {
        var repository = _scopeAccessor.GetRequiredContext<IStorageAreaRepository>();
        var area = await repository.FindByIdAsync(id, cancellationToken);
        return area.ErrorIfNone(new NotFoundError($"Storage area {id} not found"));
    }

    private async Task SaveAsync(StorageArea area, CancellationToken cancellationToken)
    {
        var repository = _scopeAccessor.GetRequiredContext<IStorageAreaRepository>();
        var unitOfWork = _scopeAccessor.GetRequiredContext<IUnitOfWork>();

        await repository.UpdateAsync(area, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
