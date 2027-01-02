using System.Diagnostics.CodeAnalysis;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Infrastructure.Framework.Models.Configuration;
using HomeInventory.Infrastructure.UserManagement;
using HomeInventory.Infrastructure.UserManagement.Models;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public class InfrastructureUserManagementDatabaseModuleTests() : BaseModuleTest<InfrastructureUserManagementDatabaseModule>(static () => new())
{
    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should().ContainSingleTransient<IUserRepository>()
            .And.ContainSingleTransient<IDatabaseConfigurationApplier>()
            .And.ContainSingleTransient<UserMapper>();
}
