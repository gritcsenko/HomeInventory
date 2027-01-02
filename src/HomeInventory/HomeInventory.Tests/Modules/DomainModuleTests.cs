using System.Diagnostics.CodeAnalysis;
using HomeInventory.Domain;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public sealed class DomainModuleTests() : BaseModuleTest<DomainModule>(static () => new())
{
    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should().ContainSingleTransient<IIdSupplier<Ulid>>()
            .And.ContainSingleTransient<IScopeFactory>()
            .And.ContainSingleSingleton<IScopeContainer>()
            .And.ContainSingleTransient<IScopeAccessor>()
            .And.ContainSingleTransient<IAmountFactory>()
            .And.ContainSingleTransient<TimeProvider>();
}
