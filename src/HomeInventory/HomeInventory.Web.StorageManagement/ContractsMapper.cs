using HomeInventory.Application.StorageManagement.Interfaces.Commands;
using HomeInventory.Application.StorageManagement.Interfaces.Queries;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;
using Riok.Mapperly.Abstractions;

namespace HomeInventory.Web.StorageManagement;

[Mapper]
public partial class ContractsMapper(IAmountFactory amountFactory)
{
    private readonly IAmountFactory _amountFactory = amountFactory;

    public Result<PutProductCommand> ToCommand(PutProductRequest contract, Ulid areaId) =>
        ToAmount(contract)
            .Select(amount => new PutProductCommand(new(areaId), new(contract.Product), amount));

    public IEnumerable<AreaResponse> ToResponse(AreasResult model) => model.Areas.Select(ToResponse);

    public IEnumerable<AreaProductResponse> ToResponse(AreaProductsResult model) => model.Products.Select(ToResponse);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    private partial AreaResponse ToResponse(StorageArea model);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(nameof(@ProductAmount.Product.Name), nameof(AreaProductResponse.Product))]
    [MapProperty(nameof(@ProductAmount.Amount.Value), nameof(AreaProductResponse.Amount))]
    [MapProperty(nameof(@ProductAmount.Amount.Unit.Name), nameof(AreaProductResponse.Unit))]
    private partial AreaProductResponse ToResponse(ProductAmount model);

    private Result<Amount> ToAmount(PutProductRequest contract) =>
        AmountUnit.TryParse(contract.Unit)
            .Where(static unit => unit.Measurement != MeasurementType.Temperature)
            .Select(unit => _amountFactory.Create(contract.Amount, unit))
            .ErrorIfNone(() => new ValidationError($"{contract.Unit} is not a unit for products", contract.Unit));

    private static string ToContract(StorageAreaName name) => name.Value;
}
