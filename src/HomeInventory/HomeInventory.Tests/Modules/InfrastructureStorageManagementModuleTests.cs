using System.Diagnostics.CodeAnalysis;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Infrastructure;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Framework.Models.Configuration;
using HomeInventory.Infrastructure.StorageManagement;
using HomeInventory.Infrastructure.StorageManagement.Models;
using HomeInventory.Infrastructure.StorageManagement.Models.Configurations;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public sealed class InfrastructureStorageManagementModuleTests() : BaseModuleTest<InfrastructureStorageManagementModule>(static () => new())
{
    [Fact]
    public void Dependencies_Should_ContainModulesOfUsedServices()
    {
        Given
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Dependencies);

        then
            .Result(static actual => actual.Should().BeEquivalentTo([typeof(InfrastructureDatabaseModule), typeof(InfrastructureSpecificationModule)]));
    }

    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should().ContainSingleTransient<IStorageAreaRepository>()
            .And.ContainSingleTransient<IDatabaseConfigurationApplier, ProductAmountModelConfigurationApplier>()
            .And.ContainSingleTransient<IDatabaseConfigurationApplier, StorageAreaModelConfigurationApplier>()
            .And.ContainSingleTransient<StorageAreaMapper>()
            .And.ContainTransient<IJsonDerivedTypeInfo>();
}
