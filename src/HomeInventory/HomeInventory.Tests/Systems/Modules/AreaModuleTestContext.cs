using HomeInventory.Domain.Persistence;
using HomeInventory.Domain.Primitives;
using HomeInventory.Tests.Domain;
using HomeInventory.Web;
using HomeInventory.Web.Modules;
using Microsoft.Extensions.Configuration;

namespace HomeInventory.Tests.Systems.Modules;

public sealed class AreaModuleTestContext : BaseApiModuleGivenTestContext<AreaModuleTestContext, AreaCarterModule>
{
    public AreaModuleTestContext(BaseTest test)
        : base(test) =>
        Customize<StorageAreaCustomization>();

    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        base.AddServices(services, configuration);
        services
            .AddScoped<ContractsMapper>()
            .AddSubstitute<IStorageAreaRepository>()
            .AddSubstitute<IUnitOfWork>();
    }
}
