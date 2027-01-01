using HomeInventory.Domain.Persistence;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Web;
using HomeInventory.Web.Modules;
using Microsoft.Extensions.Configuration;

namespace HomeInventory.Tests.Systems.Modules;

public sealed class AreaModuleTestContext : BaseApiModuleGivenTestContext<AreaModuleTestContext, AreaCarterModule>
{
    public AreaModuleTestContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<StorageAreaId>();

    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        base.AddServices(services, configuration);
        services
            .AddScoped<ContractsMapper>()
            .AddSubstitute<IStorageAreaRepository>();
    }
}
