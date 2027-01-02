using System.Diagnostics.CodeAnalysis;
using HomeInventory.Web.UserManagement;
using HomeInventory.Web.UserManagement.Configuration;
using Microsoft.Extensions.Options;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public class WebUserManagementModuleTests() : BaseModuleTest<WebUserManagementModule>(static () => new())
{
    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should()
            .ContainSingleTransient<ContractsMapper>()
            .And.ContainSingleTransient<IValidateOptions<JwtOptions>>();
}
