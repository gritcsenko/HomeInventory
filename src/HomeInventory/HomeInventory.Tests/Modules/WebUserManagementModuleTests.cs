using System.Diagnostics.CodeAnalysis;
using HomeInventory.Web.UserManagement;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public class WebUserManagementModuleTests() : BaseModuleTest<WebUserManagementModule>(static () => new())
{
    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should()
            .ContainSingleTransient<ContractsMapper>();
}
