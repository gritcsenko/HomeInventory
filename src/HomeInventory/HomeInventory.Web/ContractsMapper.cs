using HomeInventory.Application.Commands;
using HomeInventory.Application.Queries;
using HomeInventory.Application.UserManagement.Interfaces.Queries;
using HomeInventory.Contracts;
using HomeInventory.Domain.Aggregates;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;
using Riok.Mapperly.Abstractions;

namespace HomeInventory.Web;

[Mapper]
public partial class ContractsMapper
{
    public partial AuthenticateQuery ToQuery(LoginRequest contract);

    public partial PutProductCommand ToCommand(PutProductRequest contract, Ulid areaId);

    public partial LoginResponse ToResponse(AuthenticateResult model);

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

    private static Email ToModel(string email) => new(email);

    private static StorageAreaId ToModel(Ulid id) => new(id);

    private static Product ToProduct(string name) => new(name);
}
