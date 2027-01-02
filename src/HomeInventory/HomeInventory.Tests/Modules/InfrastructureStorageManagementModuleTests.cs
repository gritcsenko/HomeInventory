using System.Diagnostics.CodeAnalysis;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.StorageManagement;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public sealed class InfrastructureStorageManagementModuleTests() : BaseModuleTest<InfrastructureStorageManagementModule>(static () => new())
{
    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should().ContainTransient<IJsonDerivedTypeInfo>();
}
