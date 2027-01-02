using HomeInventory.Domain;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.UserManagement.Models;
using HomeInventory.Infrastructure.UserManagement.Models.Configurations;
using HomeInventory.Modules.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Infrastructure.UserManagement;

public sealed class InfrastructureUserManagementDatabaseModule : BaseModule
{
    public InfrastructureUserManagementDatabaseModule()
    {
        DependsOn<DomainModule>();
        DependsOn<InfrastructureDatabaseModule>();
        DependsOn<InfrastructureSpecificationModule>();
    }

    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        context.Services
            .AddScoped<IUserRepository, UserRepository>()
            .AddDatabaseConfigurationApplier<UserModelDatabaseConfigurationApplier>()
            .AddScoped<UserMapper>();
    }
}
