using System.Text.Json;
using HomeInventory.Application.Framework.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Framework.Assertions;

public static class AssertionExtensions
{
    extension(Ulid actualValue)
    {
        public UlidAssertions Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension(ProblemDetails actualValue)
    {
        public ObjectAssertions<ProblemDetails> Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension(JsonElement actualValue)
    {
        public JsonElementAssertions Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension(IServiceCollection actualValue)
    {
        public ServiceCollectionAssertions Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension<TValue>(Ok<TValue> actualValue)
    {
        public OkResultAssertions<TValue> Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension<T>(Optional<T> actualValue)
    {
        public OptionalAssertions<T> Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension<T>(Result<T> actualValue)
    {
        public ResultAssertions<T> Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension<T>(IQueryResult<T> actualValue)
        where T : notnull
    {
        public QueryResultAssertions<T> Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension(EndpointMetadataCollection actualValue)
    {
        public GenericCollectionAssertions<EndpointMetadataCollection, object> Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension(HttpMethodMetadata? actualValue)
    {
        public ObjectAssertions<HttpMethodMetadata> Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension(AuthorizeAttribute? actualValue)
    {
        public ObjectAssertions<AuthorizeAttribute> Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension(RouteEndpoint actualValue)
    {
        public RouteEndpointAssertions Should() => new(actualValue, AssertionChain.GetOrCreate());
    }

    extension(ObjectAssertions assertions)
    {
        public AndWhichConstraint<ObjectAssertions, JsonElement> BeJsonElement() =>
            new(assertions, assertions.BeAssignableTo<JsonElement>().Subject);
    }

    extension(GenericCollectionAssertions<RouteEndpoint> assertions)
    {
        public AndWhichConstraint<GenericCollectionAssertions<RouteEndpoint>, RouteEndpoint> ContainEndpoint(string routePattern, string httpMethod) =>
            assertions.ContainSingle(e =>
                e.RoutePattern.RawText == routePattern
                && e.Metadata.OfType<IHttpMethodMetadata>().First().HttpMethods.Contains(httpMethod));
    }
}
