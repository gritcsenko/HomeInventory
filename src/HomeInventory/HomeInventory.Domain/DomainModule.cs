using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.ValueObjects;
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
            .AddTransient(static _ => IdSuppliers.Ulid)
            .AddTransient<IScopeFactory, ScopeFactory>()
            .AddSingleton<IScopeContainer, ScopeContainer>()
            .AddTransient<IScopeAccessor, ScopeAccessor>()
            .AddTransient<IAmountFactory, AmountFactory>()
            .TryAddTransient(static _ => TimeProvider.System);
    }
}
