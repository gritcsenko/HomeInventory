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

    public partial LoginResponse ToResponse(AuthenticateResult model);

    public IEnumerable<AreaResponse> ToResponse(AreasResult model) => model.Areas.Select(ToResponse);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    private partial AreaResponse ToResponse(StorageArea model);

    private static string ToContract(StorageAreaName name) => name.Value;

    private static Email ToModel(string email) => new(email);
}

