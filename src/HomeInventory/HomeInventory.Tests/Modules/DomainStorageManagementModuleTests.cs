using System.Diagnostics.CodeAnalysis;
using HomeInventory.Domain.StorageManagement;
using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public sealed class DomainStorageManagementModuleTests() : BaseModuleTest<DomainStorageManagementModule>(static () => new())
{
    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should().ContainSingleSingleton<IAmountFactory>();
}
