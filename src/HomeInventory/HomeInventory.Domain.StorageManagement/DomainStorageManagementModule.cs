using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Modules.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Domain.StorageManagement;

public sealed class DomainStorageManagementModule : BaseModule
{
    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        context.Services.AddSingleton<IAmountFactory, AmountFactory>();
    }
}
