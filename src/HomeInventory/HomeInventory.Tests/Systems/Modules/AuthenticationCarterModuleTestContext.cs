using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Web;
using HomeInventory.Web.Modules;
using Microsoft.Extensions.Configuration;

namespace HomeInventory.Tests.Systems.Modules;

public sealed class AuthenticationCarterModuleTestContext(BaseTest test) : BaseApiModuleGivenTestContext<AuthenticationCarterModuleTestContext, AuthenticationCarterModule>(test)
{
    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        base.AddServices(services, configuration);
        services
            .AddScoped<ContractsMapper>()
            .AddSubstitute<IUserRepository>()
            .AddSubstitute<IUnitOfWork>();
    }
}
