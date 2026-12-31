using HomeInventory.Application.UserManagement.Interfaces;
using HomeInventory.Domain.Primitives.Ids;

namespace HomeInventory.Web.UserManagement.Authentication;

public class UlidJwtIdentityGenerator(IIdSupplier<Ulid> supplier) : IJwtIdentityGenerator
{
    private readonly IIdSupplier<Ulid> _supplier = supplier;

    public string GenerateNew() => _supplier.Supply().ToString();
}
