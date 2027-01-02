using System.Diagnostics.CodeAnalysis;
using HomeInventory.Application.UserManagement;
using HomeInventory.Application.UserManagement.Interfaces;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public class ApplicationUserManagementModuleTests() : BaseModuleTest<ApplicationUserManagementModule>(static () => new())
{
    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should()
            .ContainSingleTransient<IUserService>();
}
