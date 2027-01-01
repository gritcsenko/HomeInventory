using System.Diagnostics.CodeAnalysis;
using HomeInventory.Domain.Persistence;
using HomeInventory.Domain.Primitives;
using HomeInventory.Infrastructure;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Framework.Models.Configuration;
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models.Configurations;
using HomeInventory.Infrastructure.Persistence.Models.Interceptors;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public class InfrastructureDatabaseModuleTests() : BaseModuleTest<InfrastructureDatabaseModule>(static () => new())
{
    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should().ContainSingleScoped<IEventsPersistenceService>()
            .And.ContainSingleScoped<IStorageAreaRepository>()
            .And.ContainSingleScoped<IDatabaseConfigurationApplier, OutboxDatabaseConfigurationApplier>()
            .And.ContainSingleScoped<IDatabaseConfigurationApplier, ProductAmountModelConfigurationApplier>()
            .And.ContainSingleScoped<IDatabaseConfigurationApplier, StorageAreaModelConfigurationApplier>()
            .And.ContainSingleScoped<AmountObjectConverter>()
            .And.ContainSingleScoped<StorageAreaMapper>()
            .And.ContainSingleScoped<IDatabaseContext>()
            .And.ContainSingleScoped<IUnitOfWork>()
            .And.ContainSingleton<IJsonDerivedTypeInfo>()
            .And.ContainSingleScoped<PolymorphicDomainEventTypeResolver>()
            .And.ContainSingleScoped<PublishDomainEventsInterceptor>()
            .And.ContainSingleScoped<DatabaseContext>();
}
