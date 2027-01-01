using HomeInventory.Domain;
using HomeInventory.Domain.Events;
using HomeInventory.Domain.Persistence;
using HomeInventory.Domain.Primitives;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Framework.Models.Configuration;
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models.Configurations;
using HomeInventory.Infrastructure.Persistence.Models.Interceptors;
using HomeInventory.Infrastructure.Services;
using HomeInventory.Modules.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HomeInventory.Infrastructure;

public sealed class InfrastructureDatabaseModule : BaseModule
{
    public InfrastructureDatabaseModule()
    {
        DependsOn<DomainModule>();
        DependsOn<InfrastructureSpecificationModule>();
    }

    public override async Task AddServicesAsync(IModuleServicesContext context, CancellationToken cancellationToken = default)
    {
        await base.AddServicesAsync(context, cancellationToken);

        context.Services
            .AddScoped<IEventsPersistenceService, EventsPersistenceService>()
            .AddScoped<IStorageAreaRepository, StorageAreaRepository>()
            .AddScoped<IDatabaseConfigurationApplier, OutboxDatabaseConfigurationApplier>()
            .AddScoped<IDatabaseConfigurationApplier, ProductAmountModelConfigurationApplier>()
            .AddScoped<IDatabaseConfigurationApplier, StorageAreaModelConfigurationApplier>()
            .AddScoped<AmountObjectConverter>()
            .AddScoped<StorageAreaMapper>()
            .AddOutboxSupportFor<ProductAddedDomainEvent>()
            .AddOutboxSupportFor<ProductRemovedDomainEvent>()
            .AddScoped<PolymorphicDomainEventTypeResolver>()
            .AddScoped<PublishDomainEventsInterceptor>()
            .AddDbContext<DatabaseContext>(static (sp, builder) =>
            {
                var env = sp.GetRequiredService<IHostEnvironment>();
                builder.UseInMemoryDatabase("HomeInventory");
                builder.EnableDetailedErrors(!env.IsProduction());
                builder.EnableSensitiveDataLogging(!env.IsProduction());
            })
            .AddScoped<IDatabaseContext>(static sp => sp.GetRequiredService<DatabaseContext>())
            .AddScoped<IUnitOfWork>(static sp => sp.GetRequiredService<DatabaseContext>());
    }
}
