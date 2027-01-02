using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.Events;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure;
using HomeInventory.Infrastructure.Persistence.Models.Configurations;
using HomeInventory.Infrastructure.StorageManagement;
using HomeInventory.Modules;
using HomeInventory.Tests.Domain;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.Metrics;
using Microsoft.FeatureManagement;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class ProductEventsStorageTests() : BaseTest<ProductEventsStorageTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task ProductAddedDomainEvent_Should_BeReadBack()
    {
        await Given
            .InitializeModuleAsync();
        Given
            .New<StorageArea>(out var areaVar)
            .New<Product>(out var productVar)
            .ProductAdded(out var eventVar, areaVar, productVar)
            .Sut(out var sutVar)
            .Stored(out var storedVar, sutVar, eventVar);

        var then = When
            .Invoked(sutVar, storedVar, static (sut, stored) => sut.ConvertFromProviderTyped(stored));

        then
            .Result(eventVar, static (actual, expected) => actual.Should().Be(expected));
    }

    [Fact]
    public async Task ProductRemovedDomainEvent_Should_BeReadBack()
    {
        await Given
            .InitializeModuleAsync();
        Given
            .New<StorageArea>(out var areaVar)
            .New<Product>(out var productVar)
            .ProductRemoved(out var eventVar, areaVar, productVar)
            .Sut(out var sutVar)
            .Stored(out var storedVar, sutVar, eventVar);

        var then = When
            .Invoked(sutVar, storedVar, static (sut, stored) => sut.ConvertFromProviderTyped(stored));

        then
            .Result(eventVar, static (actual, expected) => actual.Should().Be(expected));
    }
}

public sealed class ProductEventsStorageTestsGivenContext : GivenContext<ProductEventsStorageTestsGivenContext, ValueConverter<IDomainEvent, string>>
{
    private readonly ServiceCollection _services = [];

    public ProductEventsStorageTestsGivenContext(BaseTest test)
        : base(test) =>
        Customize<StorageAreaCustomization>();

    public async Task InitializeModuleAsync()
    {
        var context = new ModuleServicesContext(_services, new ConfigurationBuilder().Build(), Substitute.For<IMetricsBuilder>(), Substitute.For<IFeatureManager>(), []);
        await new InfrastructureDatabaseModule().AddServicesAsync(context, Cancellation.Token);
        await new InfrastructureStorageManagementModule().AddServicesAsync(context, Cancellation.Token);
    }

    public ProductEventsStorageTestsGivenContext ProductAdded(out IVariable<IDomainEvent> domainEvent, IVariable<StorageArea> area, IVariable<Product> product) =>
        New(out domainEvent, area, product, (a, p) => new ProductAddedDomainEvent(IdSuppliers.Ulid, DateTime, a, p));

    public ProductEventsStorageTestsGivenContext ProductRemoved(out IVariable<IDomainEvent> domainEvent, IVariable<StorageArea> area, IVariable<Product> product) =>
        New(out domainEvent, area, product, (a, p) => new ProductRemovedDomainEvent(IdSuppliers.Ulid, DateTime, a, p));

    public ProductEventsStorageTestsGivenContext Stored(out IVariable<string> stored, IVariable<ValueConverter<IDomainEvent, string>> sut, IVariable<IDomainEvent> domainEvent) =>
        New(out stored, sut, domainEvent, static (s, e) => s.ConvertToProviderTyped(e));

    protected override ValueConverter<IDomainEvent, string> CreateSut()
    {
        using var provider = _services.BuildServiceProvider();
        var options = OutboxDatabaseConfigurationApplier.CreateOptions(provider.GetRequiredService<PolymorphicDomainEventTypeResolver>());
        return new OutboxMessageConfiguration(options).CreateContentConverter();
    }
}
