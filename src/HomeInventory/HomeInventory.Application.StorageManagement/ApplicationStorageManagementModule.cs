using HomeInventory.Application.StorageManagement.Interfaces;
using HomeInventory.Domain;
using HomeInventory.Modules.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Application.StorageManagement;

public sealed class ApplicationStorageManagementModule : BaseModule
{
    public ApplicationStorageManagementModule() => DependsOn<DomainModule>();

    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        context.Services.AddTransient<IStorageAreaService, StorageAreaService>();
    }
}
