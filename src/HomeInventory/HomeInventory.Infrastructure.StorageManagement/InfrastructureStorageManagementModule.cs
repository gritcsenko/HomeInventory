using HomeInventory.Domain.StorageManagement.Events;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Framework.Models.Configuration;
using HomeInventory.Infrastructure.StorageManagement.Models;
using HomeInventory.Infrastructure.StorageManagement.Models.Configurations;
using HomeInventory.Modules.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Infrastructure.StorageManagement;

public sealed class InfrastructureStorageManagementModule : BaseModule
{
    public InfrastructureStorageManagementModule()
    {
        DependsOn<InfrastructureDatabaseModule>();
        DependsOn<InfrastructureSpecificationModule>();
    }

    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        context.Services
            .AddScoped<IStorageAreaRepository, StorageAreaRepository>()
            .AddScoped<IDatabaseConfigurationApplier, ProductAmountModelConfigurationApplier>()
            .AddScoped<IDatabaseConfigurationApplier, StorageAreaModelConfigurationApplier>()
            .AddScoped<StorageAreaMapper>()
            .AddOutboxSupportFor<ProductAddedDomainEvent>()
            .AddOutboxSupportFor<ProductRemovedDomainEvent>();
    }
}
