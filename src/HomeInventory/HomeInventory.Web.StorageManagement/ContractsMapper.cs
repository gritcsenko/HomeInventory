using HomeInventory.Application.StorageManagement.Interfaces.Commands;
using HomeInventory.Application.StorageManagement.Interfaces.Queries;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;
using Riok.Mapperly.Abstractions;

namespace HomeInventory.Web.StorageManagement;

[Mapper]
public partial class ContractsMapper
{
    public partial PutProductCommand ToCommand(PutProductRequest contract, Ulid areaId);

    public IEnumerable<AreaResponse> ToResponse(AreasResult model) => model.Areas.Select(ToResponse);

    public IEnumerable<AreaProductResponse> ToResponse(AreaProductsResult model) => model.Products.Select(ToResponse);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    private partial AreaResponse ToResponse(StorageArea model);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(nameof(@ProductAmount.Product.Name), nameof(AreaProductResponse.Product))]
    [MapProperty(nameof(@ProductAmount.Amount.Value), nameof(AreaProductResponse.Amount))]
    [MapProperty(nameof(@ProductAmount.Amount.Unit.Name), nameof(AreaProductResponse.Unit))]
    private partial AreaProductResponse ToResponse(ProductAmount model);

    private static string ToContract(StorageAreaName name) => name.Value;

    private static StorageAreaId ToModel(Ulid id) => new(id);

    private static Product ToProduct(string name) => new(name);
}
