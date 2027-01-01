using HomeInventory.Domain.StorageManagement.Events;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Modules.Interfaces;

namespace HomeInventory.Infrastructure.StorageManagement;

public sealed class InfrastructureStorageManagementModule : BaseModule
{
    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        context.Services
            .AddOutboxSupportFor<ProductAddedDomainEvent>()
            .AddOutboxSupportFor<ProductRemovedDomainEvent>();
    }
}
