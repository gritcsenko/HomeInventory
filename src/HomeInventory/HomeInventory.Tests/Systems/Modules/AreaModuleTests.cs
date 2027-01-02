using System.Diagnostics.CodeAnalysis;
using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Application.StorageManagement.Interfaces;
using HomeInventory.Application.StorageManagement.Interfaces.Queries;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.StorageManagement.Errors;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Web.Framework;
using HomeInventory.Web.Framework.Infrastructure;
using HomeInventory.Web.StorageManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
                dataSources.Should().ContainSingle()
                    .Which.Endpoints.OfType<RouteEndpoint>().Should().SatisfyRespectively(
                        endpoint => EnsureEndpoint(endpoint, module, RoutePatternFactory.Parse(""), HttpMethod.Get),
                        endpoint => EnsureEndpoint(endpoint, module, RoutePatterns.FromSegments("{areaId}", "products", ""), HttpMethod.Get),
                        endpoint => EnsureEndpoint(endpoint, module, RoutePatterns.FromSegments("{areaId}", "products", ""), HttpMethod.Post)));
    }

    [Fact]
    [SuppressMessage("Non-substitutable member", "NS1004:Argument matcher used with a non-virtual member of a class.")]
    public async Task GetAllAsync_OnSuccess_ReturnsAreas()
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
                    .Which.Value.Should().Equal(expected.Areas.Select(static a => new AreaResponse(a.Id.ToString(), a.Name.Value))));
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

    [Fact]
    public async Task GetProductsAsync_OnSuccess_ReturnsProducts()
    {
        await Given
            .HttpContext(out var contextVar)
            .New<StorageAreaId>(out var idVar)
            .New<AreaProductsResult>(out var productsVar)
            .SubstituteFor(out IVariable<IStorageAreaService> areaServiceVar, idVar, productsVar, (s, id, r) =>
                s.GetProductsAsync(new(id), Cancellation.Token).Returns(QueryResult.From(r)))
            .InitializeHostAsync();

        var then = await When
            .InvokedAsync(areaServiceVar, idVar, contextVar, static (areaService, id, context, ct) => AreaCarterModule.GetProductsAsync(id.Value, areaService, context.RequestServices.GetRequiredService<IStorageAreaRepository>(), context, context.RequestServices.GetRequiredService<IProblemDetailsFactory>(), context.RequestServices.GetRequiredService<IScopeAccessor>(), context.RequestServices.GetRequiredService<ContractsMapper>(), ct));

        then
            .Result(productsVar, static (actual, expected) =>
                actual.Result.Should().BeOfType<Ok<IEnumerable<AreaProductResponse>>>()
                    .Which.Value.Should().Equal(expected.Products.Select(static p => new AreaProductResponse(p.Product.Name, p.Amount.Value, p.Amount.Unit.Name))));
    }

    [Fact]
    public async Task GetProductsAsync_OnFailure_ReturnsError()
    {
        await Given
            .HttpContext(out var contextVar)
            .New<StorageAreaId>(out var idVar)
            .New<NotFoundError>(out var errorVar)
            .SubstituteFor(out IVariable<IStorageAreaService> areaServiceVar, idVar, errorVar, (s, id, e) =>
                s.GetProductsAsync(new(id), Cancellation.Token).Returns(QueryResult.From<AreaProductsResult>(e)))
            .InitializeHostAsync();

        var then = await When
            .InvokedAsync(areaServiceVar, idVar, contextVar, static (areaService, id, context, ct) => AreaCarterModule.GetProductsAsync(id.Value, areaService, context.RequestServices.GetRequiredService<IStorageAreaRepository>(), context, context.RequestServices.GetRequiredService<IProblemDetailsFactory>(), context.RequestServices.GetRequiredService<IScopeAccessor>(), context.RequestServices.GetRequiredService<ContractsMapper>(), ct));

        then
            .Result(errorVar, static (actual, error) =>
                actual.Result.Should().BeOfType<ProblemHttpResult>()
                    .Which.ProblemDetails.Should().Match(x => x.Title == error.GetType().Name)
                    .And.Match(x => x.Detail == error.Message));
    }

    [Fact]
    public async Task PutProductAsync_OnSuccess_ReturnsHttp204()
    {
        await Given
            .HttpContext(out var contextVar)
            .New<StorageAreaId>(out var idVar)
            .New<ProductAmount>(out var productVar)
            .Request(out var requestVar, productVar)
            .SubstituteFor(out IVariable<IStorageAreaService> areaServiceVar, idVar, productVar, (s, id, p) =>
                s.PutProductAsync(new(id, p.Product, p.Amount), Cancellation.Token).Returns(None.Default))
            .InitializeHostAsync();

        var then = await When
            .InvokedAsync(areaServiceVar, idVar, requestVar, contextVar, static (areaService, id, body, context, ct) => AreaCarterModule.PutProductAsync(id.Value, body, areaService, context.RequestServices.GetRequiredService<IStorageAreaRepository>(), context.RequestServices.GetRequiredService<IUnitOfWork>(), context, context.RequestServices.GetRequiredService<IScopeAccessor>(), context.RequestServices.GetRequiredService<IProblemDetailsFactory>(), context.RequestServices.GetRequiredService<ContractsMapper>(), ct));

        then
            .Result(static actual => actual.Result.Should().BeOfType<NoContent>());
    }

    [Fact]
    public async Task PutProductAsync_OnFailure_ReturnsError()
    {
        await Given
            .HttpContext(out var contextVar)
            .New<StorageAreaId>(out var idVar)
            .New<ProductAmount>(out var productVar)
            .Request(out var requestVar, productVar)
            .New<DuplicateProductError>(out var errorVar)
            .SubstituteFor(out IVariable<IStorageAreaService> areaServiceVar, idVar, productVar, errorVar, (s, id, p, e) =>
                s.PutProductAsync(new(id, p.Product, p.Amount), Cancellation.Token).Returns(e))
            .InitializeHostAsync();

        var then = await When
            .InvokedAsync(areaServiceVar, idVar, requestVar, contextVar, static (areaService, id, body, context, ct) => AreaCarterModule.PutProductAsync(id.Value, body, areaService, context.RequestServices.GetRequiredService<IStorageAreaRepository>(), context.RequestServices.GetRequiredService<IUnitOfWork>(), context, context.RequestServices.GetRequiredService<IScopeAccessor>(), context.RequestServices.GetRequiredService<IProblemDetailsFactory>(), context.RequestServices.GetRequiredService<ContractsMapper>(), ct));

        then
            .Result(errorVar, static (actual, error) =>
                actual.Result.Should().BeOfType<ProblemHttpResult>()
                    .Which.ProblemDetails.Should().Match(x => x.Title == error.GetType().Name)
                    .And.Match(x => x.Detail == error.Message));
    }

    [Theory]
    [InlineData(1, "Unknown")]
    [InlineData(1, nameof(AmountUnit.Kelvin))]
    [InlineData(1, nameof(AmountUnit.Celsius))]
    [InlineData(0.5, nameof(AmountUnit.Piece))]
    public async Task PutProductAsync_OnInvalidAmount_ReturnsErrorWithoutCallingService(decimal amount, string unit)
    {
        await Given
            .HttpContext(out var contextVar)
            .New<StorageAreaId>(out var idVar)
            .New<Product>(out var productVar)
            .New(out var requestVar, productVar, product => new PutProductRequest(product.Name, amount, unit))
            .SubstituteFor<IStorageAreaService>(out var areaServiceVar)
            .InitializeHostAsync();

        var then = await When
            .InvokedAsync(areaServiceVar, idVar, requestVar, contextVar, static (areaService, id, body, context, ct) => AreaCarterModule.PutProductAsync(id.Value, body, areaService, context.RequestServices.GetRequiredService<IStorageAreaRepository>(), context.RequestServices.GetRequiredService<IUnitOfWork>(), context, context.RequestServices.GetRequiredService<IScopeAccessor>(), context.RequestServices.GetRequiredService<IProblemDetailsFactory>(), context.RequestServices.GetRequiredService<ContractsMapper>(), ct));

        then
            .Result(static actual =>
                actual.Result.Should().BeOfType<ProblemHttpResult>()
                    .Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest))
            .Ensure(areaServiceVar, static areaService => areaService.ReceivedCalls().Should().BeEmpty());
    }

    private static void EnsureEndpoint(RouteEndpoint endpoint, AreaCarterModule module, RoutePattern pattern, HttpMethod method)
    {
        var metadata = endpoint.Should().HaveRoutePattern(module.GroupPrefix, pattern)
            .And.Subject.Metadata.Should().NotBeEmpty();

        metadata
            .And.Subject.GetMetadata<AuthorizeAttribute>().Should().NotBeNull()
            .And.Subject.Policy.Should().Be("Dynamic");

        metadata
            .And.Subject.GetMetadata<HttpMethodMetadata>().Should().NotBeNull()
            .And.Subject.HttpMethods.Should().Contain(method.Method);
    }
}
