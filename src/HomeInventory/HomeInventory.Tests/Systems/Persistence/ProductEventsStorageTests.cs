using System.Text.Json;
using HomeInventory.Domain.Events;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure;
using HomeInventory.Infrastructure.Persistence.Models.Configurations;
using HomeInventory.Modules;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.Metrics;
using Microsoft.FeatureManagement;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class ProductEventsStorageTests : BaseTest
{
    public ProductEventsStorageTests() => Fixture.CustomizeId<ProductId>();

    [Fact]
    public async Task ProductAddedEvent_Should_BeReadBack()
    {
        var expected = new ProductAddedEvent(IdSuppliers.Ulid.Supply(), DateTime.GetUtcNow(), Fixture.Create<ProductId>(), Fixture.Create<string>());
        var options = await CreateOptionsAsync();
        var stored = JsonSerializer.Serialize<IDomainEvent>(expected, options);

        var actual = JsonSerializer.Deserialize<IDomainEvent>(stored, options);

        actual.Should().Be(expected);
    }

    [Fact]
    public async Task ProductRemovedEvent_Should_BeReadBack()
    {
        var expected = new ProductRemovedEvent(IdSuppliers.Ulid.Supply(), DateTime.GetUtcNow(), Fixture.Create<ProductId>(), Fixture.Create<string>());
        var options = await CreateOptionsAsync();
        var stored = JsonSerializer.Serialize<IDomainEvent>(expected, options);

        var actual = JsonSerializer.Deserialize<IDomainEvent>(stored, options);

        actual.Should().Be(expected);
    }

    private async Task<JsonSerializerOptions> CreateOptionsAsync()
    {
        var services = new ServiceCollection();
        var context = new ModuleServicesContext(services, Substitute.For<IConfiguration>(), Substitute.For<IMetricsBuilder>(), Substitute.For<IFeatureManager>(), []);
        await new InfrastructureDatabaseModule().AddServicesAsync(context, Cancellation.Token);
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        return OutboxDatabaseConfigurationApplier.CreateOptions(scope.ServiceProvider.GetRequiredService<PolymorphicDomainEventTypeResolver>());
    }
}
