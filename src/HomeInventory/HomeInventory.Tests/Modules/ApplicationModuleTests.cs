using System.Diagnostics.CodeAnalysis;
using HomeInventory.Application;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public class ApplicationModuleTests() : BaseModuleTest<ApplicationModule>(static () => new())
{
    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should().ContainSingleScoped<IStorageAreaService>();
}
