using Carter;
using HomeInventory.Domain;
using HomeInventory.Modules.Interfaces;
using HomeInventory.Web.Authorization.Dynamic;
using HomeInventory.Web.ErrorHandling;
using HomeInventory.Web.Framework;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Web.StorageManagement;

public sealed class WebStorageManagementModule : BaseModuleWithCarter
{
    public WebStorageManagementModule()
    {
        DependsOn<DomainModule>();
        DependsOn<DynamicWebAuthorizationModule>();
        DependsOn<WebErrorHandlingModule>();
    }

    public override void Configure(CarterConfigurator configurator) => AddCarterModulesFromCurrentAssembly(configurator);

    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        context.Services.AddSingleton<ContractsMapper>();
    }
}
