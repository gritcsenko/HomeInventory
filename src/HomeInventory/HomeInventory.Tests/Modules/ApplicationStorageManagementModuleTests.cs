using System.Diagnostics.CodeAnalysis;
using HomeInventory.Application.StorageManagement;
using HomeInventory.Application.StorageManagement.Interfaces;
using HomeInventory.Domain;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public sealed class ApplicationStorageManagementModuleTests() : BaseModuleTest<ApplicationStorageManagementModule>(static () => new())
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
        services.Should().ContainSingleTransient<IStorageAreaService>();
}
