using HomeInventory.Domain.StorageManagement.Events;
using HomeInventory.Infrastructure.Framework;

namespace HomeInventory.Tests.DependencyInjection;

[UnitTest]
public sealed class InfrastructureFrameworkServiceCollectionExtensionsTests() : BaseTest<InfrastructureFrameworkServiceCollectionExtensionsTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void AddOutboxSupportFor_Should_RegisterTypeOfEvent()
    {
        Given
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, static sut => sut.AddOutboxSupportFor<ProductAddedDomainEvent>());

        then
            .Result(static actual =>
            {
                actual.Should().ContainSingleTransient<IJsonDerivedTypeInfo>();
                using var provider = actual.BuildServiceProvider();
                provider.GetRequiredService<IJsonDerivedTypeInfo>().DerivedTypes.Should().ContainSingle()
                    .Which.DerivedType.Should().Be<ProductAddedDomainEvent>();
            });
    }
}

public sealed class InfrastructureFrameworkServiceCollectionExtensionsTestsGivenContext(BaseTest test) : GivenContext<InfrastructureFrameworkServiceCollectionExtensionsTestsGivenContext, IServiceCollection>(test)
{
    protected override IServiceCollection CreateSut() => new ServiceCollection();
}
