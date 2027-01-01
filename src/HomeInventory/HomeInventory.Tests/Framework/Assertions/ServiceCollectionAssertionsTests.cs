using Xunit.Sdk;

namespace HomeInventory.Tests.Framework.Assertions;

[UnitTest]
public class ServiceCollectionAssertionsTests : BaseTest
{
    [Fact]
    public void ContainSingleScoped_ShouldPass_WhenServiceHasSeveralImplementations()
    {
        var services = new ServiceCollection()
            .AddScoped<IService, FirstService>()
            .AddScoped<IService, SecondService>();
        var sut = services.Should();

        Action action = () => sut.ContainSingleScoped<IService, SecondService>();

        action.Should().NotThrow();
    }

    [Fact]
    public void ContainSingleScoped_ShouldThrow_WhenImplementationIsMissing()
    {
        var services = new ServiceCollection()
            .AddScoped<IService, FirstService>();
        var sut = services.Should();

        Action action = () => sut.ContainSingleScoped<IService, SecondService>();

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void ContainSingleScoped_ShouldThrow_WhenImplementationIsRegisteredTwice()
    {
        var services = new ServiceCollection()
            .AddScoped<IService, FirstService>()
            .AddScoped<IService, FirstService>();
        var sut = services.Should();

        Action action = () => sut.ContainSingleScoped<IService, FirstService>();

        action.Should().Throw<XunitException>();
    }

    [Fact]
    public void ContainScoped_ShouldPass_WhenServiceIsRegisteredTwice()
    {
        var services = new ServiceCollection()
            .AddScoped<IService, FirstService>()
            .AddScoped<IService, SecondService>();
        var sut = services.Should();

        Action action = () => sut.ContainScoped<IService>();

        action.Should().NotThrow();
    }

    [Fact]
    public void ContainScoped_ShouldThrow_WhenServiceHasAnotherLifetime()
    {
        var services = new ServiceCollection()
            .AddSingleton<IService, FirstService>();
        var sut = services.Should();

        Action action = () => sut.ContainScoped<IService>();

        action.Should().Throw<XunitException>();
    }

    private interface IService;

    private sealed class FirstService : IService;

    private sealed class SecondService : IService;
}
