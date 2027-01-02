using System.Diagnostics.CodeAnalysis;
using HomeInventory.Domain;
using HomeInventory.Web.Authorization.Dynamic;
using HomeInventory.Web.ErrorHandling;
using HomeInventory.Web.Framework;
using HomeInventory.Web.StorageManagement;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public sealed class WebStorageManagementModuleTests() : BaseModuleTest<WebStorageManagementModule>(static () => new())
{
    [Fact]
    public void Dependencies_Should_ContainModulesOfUsedServices()
    {
        Given
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Dependencies);

        then
            .Result(static actual => actual.Should().BeEquivalentTo([typeof(WebCarterSupportModule), typeof(DomainModule), typeof(DynamicWebAuthorizationModule), typeof(WebErrorHandlingModule)]));
    }

    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should().ContainSingleSingleton<ContractsMapper>();
}
