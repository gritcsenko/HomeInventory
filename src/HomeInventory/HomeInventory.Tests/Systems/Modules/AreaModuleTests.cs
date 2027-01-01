using System.Diagnostics.CodeAnalysis;
using HomeInventory.Application;
using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Application.Queries;
using HomeInventory.Contracts;
using HomeInventory.Domain.Persistence;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Web;
using HomeInventory.Web.Framework.Infrastructure;
using HomeInventory.Web.Modules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;

namespace HomeInventory.Tests.Systems.Modules;

[UnitTest]
public sealed class AreaModuleTests() : BaseApiModuleTests<AreaModuleTestContext>(static t => new(t))
{
    [Fact]
    public async Task AddRoutes_ShouldRegister()
    {
        await Given
            .DataSources(out var dataSourcesVar)
            .RouteBuilder(out var routeBuilderVar, dataSourcesVar)
            .Sut(out var sutVar)
            .InitializeHostAsync();

        var then = When
            .Invoked(sutVar, routeBuilderVar, static (sut, routeBuilder) => sut.AddRoutes(routeBuilder));

        then
            .Ensure(sutVar, dataSourcesVar, static (module, dataSources) =>
            {
                var metadata = dataSources.Should().ContainSingle()
                    .Which.Endpoints.OfType<RouteEndpoint>().Should().ContainSingle()
                    .Which.Should().HaveRoutePattern(module.GroupPrefix, RoutePatternFactory.Parse(""))
                    .And.Subject.Metadata.Should().NotBeEmpty();

                metadata
                    .And.Subject.GetMetadata<AuthorizeAttribute>().Should().NotBeNull()
                    .And.Subject.Policy.Should().Be("Dynamic");

                metadata
                    .And.Subject.GetMetadata<HttpMethodMetadata>().Should().NotBeNull()
                    .And.Subject.HttpMethods.Should().Contain(HttpMethod.Get.Method);
            });
    }

    [Fact]
    [SuppressMessage("Non-substitutable member", "NS1004:Argument matcher used with a non-virtual member of a class.")]
    public async Task GetAllAsync_OnSuccess_ReturnsNamesOfAreas()
    {
        await Given
            .HttpContext(out var contextVar)
            .New<AreasResult>(out var areasVar)
            .SubstituteFor(out IVariable<IStorageAreaService> areaServiceVar, areasVar, (s, r) =>
                s.GetAllAsync(Arg.Any<AllAreasQuery>(), Cancellation.Token).Returns(QueryResult.From(r)))
            .InitializeHostAsync();

        var then = await When
            .InvokedAsync(areaServiceVar, contextVar, static (areaService, context, ct) => AreaCarterModule.GetAllAsync(areaService, context.RequestServices.GetRequiredService<IStorageAreaRepository>(), context, context.RequestServices.GetRequiredService<IProblemDetailsFactory>(), context.RequestServices.GetRequiredService<IScopeAccessor>(), context.RequestServices.GetRequiredService<ContractsMapper>(), ct));

        then
            .Result(areasVar, static (actual, expected) =>
                actual.Result.Should().BeOfType<Ok<IEnumerable<AreaResponse>>>()
                    .Which.Value.Should().Equal(expected.Areas.Select(static a => new AreaResponse(a.Name.Value))));
    }

    [Fact]
    [SuppressMessage("Non-substitutable member", "NS1004:Argument matcher used with a non-virtual member of a class.")]
    public async Task GetAllAsync_OnFailure_ReturnsError()
    {
        await Given
            .HttpContext(out var contextVar)
            .New<NotFoundError>(out var errorVar)
            .SubstituteFor(out IVariable<IStorageAreaService> areaServiceVar, errorVar, (s, e) =>
                s.GetAllAsync(Arg.Any<AllAreasQuery>(), Cancellation.Token).Returns(QueryResult.From<AreasResult>(e)))
            .InitializeHostAsync();

        var then = await When
            .InvokedAsync(areaServiceVar, contextVar, static (areaService, context, ct) => AreaCarterModule.GetAllAsync(areaService, context.RequestServices.GetRequiredService<IStorageAreaRepository>(), context, context.RequestServices.GetRequiredService<IProblemDetailsFactory>(), context.RequestServices.GetRequiredService<IScopeAccessor>(), context.RequestServices.GetRequiredService<ContractsMapper>(), ct));

        then
            .Result(errorVar, static (actual, error) =>
                actual.Result.Should().BeOfType<ProblemHttpResult>()
                    .Which.ProblemDetails.Should().Match(x => x.Title == error.GetType().Name)
                    .And.Match(x => x.Detail == error.Message));
    }
}
