using System.Diagnostics.CodeAnalysis;
using HomeInventory.Domain;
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
    [Fact]
    public void Dependencies_Should_ContainDomainModule()
    {
        var sut = new InfrastructureDatabaseModule();

        var actual = sut.Dependencies;

        actual.Should().Contain(typeof(DomainModule));
    }

    protected override void EnsureRegistered(IServiceCollection services)
    {
        services.Should().ContainSingleScoped<IEventsPersistenceService>()
            .And.ContainScoped<IDatabaseConfigurationApplier>()
            .And.ContainSingleSingleton<AmountObjectConverter>()
            .And.ContainSingleScoped<ProductMapper>()
            .And.ContainSingleScoped<IDatabaseContext>()
            .And.ContainSingleScoped<IUnitOfWork>()
            .And.ContainSingleScoped<PolymorphicDomainEventTypeResolver>()
            .And.ContainSingleScoped<PublishDomainEventsInterceptor>()
            .And.ContainSingleScoped<DatabaseContext>();
        services.Where(static d => d.ServiceType == typeof(IDatabaseConfigurationApplier))
            .Select(static d => d.ImplementationType)
            .Should().BeEquivalentTo(
            [
                typeof(OutboxDatabaseConfigurationApplier),
                typeof(ProductModelDatabaseConfigurationApplier),
                typeof(ProductAmountModelDatabaseConfigurationApplier),
            ]);
    }
}
