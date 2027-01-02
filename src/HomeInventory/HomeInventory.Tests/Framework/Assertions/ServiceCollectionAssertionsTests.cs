using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class ServiceCollectionAssertionsTests() : BaseTest<ServiceCollectionAssertionsTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void ContainSingleTransient_ShouldPass_WhenServiceHasSeveralImplementations()
    {
        Given
            .New(out var servicesVar, static () => new ServiceCollection()
                .AddTransient<IService, FirstService>()
                .AddTransient<IService, SecondService>())
            .Sut(out var sutVar, servicesVar);

        var then = When
            .Invoked(sutVar, static sut => sut.ContainSingleTransient<IService, SecondService>());

        then
            .Result(static actual => actual.Which.ImplementationType.Should().Be<SecondService>());
    }

    [Fact]
    public void ContainSingleScoped_ShouldPass_WhenServiceHasSeveralImplementations()
    {
        Given
            .New(out var servicesVar, static () => new ServiceCollection()
                .AddScoped<IService, FirstService>()
                .AddScoped<IService, SecondService>())
            .Sut(out var sutVar, servicesVar);

        var then = When
            .Invoked(sutVar, static sut => sut.ContainSingleScoped<IService, SecondService>());

        then
            .Result(static actual => actual.Which.ImplementationType.Should().Be<SecondService>());
    }

    [Fact]
    public void ContainSingleScoped_ShouldThrow_WhenImplementationIsMissing()
    {
        Given
            .New(out var servicesVar, static () => new ServiceCollection()
                .AddScoped<IService, FirstService>())
            .Sut(out var sutVar, servicesVar);

        var then = When
            .Caught(sutVar, static sut => sut.ContainSingleScoped<IService, SecondService>());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Contain(nameof(SecondService)));
    }

    [Fact]
    public void ContainSingleScoped_ShouldThrow_WhenImplementationIsRegisteredTwice()
    {
        Given
            .New(out var servicesVar, static () => new ServiceCollection()
                .AddScoped<IService, FirstService>()
                .AddScoped<IService, FirstService>())
            .Sut(out var sutVar, servicesVar);

        var then = When
            .Caught(sutVar, static sut => sut.ContainSingleScoped<IService, FirstService>());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Contain(nameof(FirstService)));
    }

    [Fact]
    public void ContainSingleton_ShouldPass_WhenServiceIsRegisteredTwice()
    {
        Given
            .New(out var servicesVar, static () => new ServiceCollection()
                .AddSingleton<IService, FirstService>()
                .AddSingleton<IService, SecondService>())
            .Sut(out var sutVar, servicesVar);

        var then = When
            .Invoked(sutVar, static sut => sut.ContainSingleton<IService>());

        then
            .Result(sutVar, static (actual, sut) => actual.And.Subject.Should().BeSameAs(sut.Subject));
    }

    [Fact]
    public void ContainScoped_ShouldPass_WhenServiceIsRegisteredTwice()
    {
        Given
            .New(out var servicesVar, static () => new ServiceCollection()
                .AddScoped<IService, FirstService>()
                .AddScoped<IService, SecondService>())
            .Sut(out var sutVar, servicesVar);

        var then = When
            .Invoked(sutVar, static sut => sut.ContainScoped<IService>());

        then
            .Result(sutVar, static (actual, sut) => actual.And.Subject.Should().BeSameAs(sut.Subject));
    }

    [Fact]
    public void ContainScoped_ShouldThrow_WhenServiceHasAnotherLifetime()
    {
        Given
            .New(out var servicesVar, static () => new ServiceCollection()
                .AddSingleton<IService, FirstService>())
            .Sut(out var sutVar, servicesVar);

        var then = When
            .Caught(sutVar, static sut => sut.ContainScoped<IService>());

        then
            .Exception<XunitException>(static ex => ex.Which.Message.Should().Contain(nameof(IService)));
    }

    private interface IService;

    private sealed class FirstService : IService;

    private sealed class SecondService : IService;
}

public sealed class ServiceCollectionAssertionsTestsGivenContext(BaseTest test) : GivenContext<ServiceCollectionAssertionsTestsGivenContext, ServiceCollectionAssertions, IServiceCollection>(test)
{
    protected override ServiceCollectionAssertions CreateSut(IServiceCollection arg) => arg.Should();
}
