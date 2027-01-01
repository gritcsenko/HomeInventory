using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Modules.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HomeInventory.Domain;

public sealed class DomainModule : BaseModule
{
    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        context.Services
            .AddSingleton(IdSuppliers.Ulid)
            .AddSingleton<IScopeFactory, ScopeFactory>()
            .AddSingleton<IScopeContainer, ScopeContainer>()
            .AddSingleton<IScopeAccessor, ScopeAccessor>()
            .TryAddTransient(static _ => TimeProvider.System);
    }
}
