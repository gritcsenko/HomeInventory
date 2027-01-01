using System.Diagnostics.CodeAnalysis;
using HomeInventory.Web;
using HomeInventory.Web.Authorization.Dynamic;
using HomeInventory.Web.Framework;
using Microsoft.AspNetCore.Authorization;

namespace HomeInventory.Tests.Modules;

[SuppressMessage("ReSharper", "UnusedType.Global")]
public class DynamicWebAuthorizationModuleTests() : BaseModuleTest<DynamicWebAuthorizationModule>(static () => new())
{
    [Fact]
    public void Dependencies_Should_ContainModulesThatMapEndpointsAndAuthenticate()
    {
        Given
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, static sut => sut.Dependencies);

        then
            .Result(static actual => actual.Should().BeEquivalentTo([typeof(WebCarterSupportModule), typeof(WebModule)]));
    }

    protected override void EnsureRegistered(IServiceCollection services) =>
        services.Should()
            .ContainSingleSingleton<PermissionList>()
            .And.ContainTransient<IAuthorizationHandler>();
}

