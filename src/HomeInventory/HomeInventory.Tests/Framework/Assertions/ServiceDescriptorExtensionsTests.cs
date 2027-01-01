namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class ServiceDescriptorExtensionsTests() : BaseTest<ServiceDescriptorExtensionsTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void GetInstance_ShouldReturnFromImplementationInstance()
    {
        Given
            .New<object>(out var expectedVar)
            .SubstituteFor<IServiceProvider>(out var providerVar)
            .New(out var sutVar, expectedVar, static expected => ServiceDescriptor.Singleton(expected.GetType(), expected));

        var then = When
            .Invoked(sutVar, providerVar, static (sut, provider) => sut.GetInstance(provider)!);

        then
            .Result(expectedVar, static (actual, expected) => actual.Should().BeSameAs(expected));
    }

    [Fact]
    public void GetInstance_ShouldReturnFromImplementationFactory()
    {
        Given
            .New<object>(out var expectedVar)
            .SubstituteFor<IServiceProvider>(out var providerVar)
            .New(out var sutVar, expectedVar, providerVar, static (expected, provider) => ServiceDescriptor.Singleton(expected.GetType(), sp =>
            {
                sp.Should().BeSameAs(provider);
                return expected;
            }));

        var then = When
            .Invoked(sutVar, providerVar, static (sut, provider) => sut.GetInstance(provider)!);

        then
            .Result(expectedVar, static (actual, expected) => actual.Should().BeSameAs(expected));
    }

    [Fact]
    public void GetInstance_ShouldReturnFromImplementationType()
    {
        Given
            .SubstituteFor<IServiceProvider>(out var providerVar)
            .New(out var sutVar, static () => ServiceDescriptor.Singleton<object, object>());

        var then = When
            .Invoked(sutVar, providerVar, static (sut, provider) => sut.GetInstance(provider)!);

        then
            .Result(static actual => actual.Should().BeOfType<object>());
    }
}

public sealed class ServiceDescriptorExtensionsTestsGivenContext(BaseTest test) : GivenContext<ServiceDescriptorExtensionsTestsGivenContext>(test);
