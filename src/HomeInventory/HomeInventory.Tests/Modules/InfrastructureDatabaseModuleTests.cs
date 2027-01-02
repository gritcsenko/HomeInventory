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
    public void Dependencies_Should_ContainModulesOfUsedServices()
    {
        Given
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Dependencies);

        then
            .Result(static actual => actual.Should().BeEquivalentTo([typeof(DomainModule)]));
    }

    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should().ContainSingleTransient<IEventsPersistenceService>()
            .And.ContainSingleTransient<IDatabaseConfigurationApplier, OutboxDatabaseConfigurationApplier>()
            .And.ContainSingleTransient<AmountObjectConverter>()
            .And.ContainSingleScoped<IDatabaseContext>()
            .And.ContainSingleScoped<IUnitOfWork>()
            .And.ContainSingleTransient<PolymorphicDomainEventTypeResolver>()
            .And.ContainSingleTransient<PublishDomainEventsInterceptor>()
            .And.ContainSingleScoped<DatabaseContext>();
}
