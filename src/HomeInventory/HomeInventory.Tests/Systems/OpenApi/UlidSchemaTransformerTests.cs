using System.Text.Json;
using HomeInventory.Web.OpenApi;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace HomeInventory.Tests.Systems.OpenApi;

[UnitTest]
public sealed class UlidSchemaTransformerTests() : BaseTest<UlidSchemaTransformerTestsGivenContext>(static t => new(t))
{
    [Theory]
    [InlineData(typeof(Ulid), JsonSchemaType.String)]
    [InlineData(typeof(Guid), null)]
    public async Task TransformAsync_Should_DescribeOnlyUlid_AsString(Type type, JsonSchemaType? expected)
    {
        Given
            .New<OpenApiSchema>(out var schemaVar, static () => new())
            .TypeContext(out var contextVar, type)
            .Sut(out var sutVar);

        var then = await When
            .InvokedAsync(sutVar, schemaVar, contextVar, static async (sut, schema, context, t) =>
            {
                await sut.TransformAsync(schema, context, t);
                return schema;
            });

        then
            .Result(actual => actual.Type.Should().Be(expected));
    }
}

public sealed class UlidSchemaTransformerTestsGivenContext(BaseTest test) : GivenContext<UlidSchemaTransformerTestsGivenContext, IOpenApiSchemaTransformer>(test)
{
    public UlidSchemaTransformerTestsGivenContext TypeContext(out IVariable<OpenApiSchemaTransformerContext> context, Type type) =>
        New(out context, () => new()
        {
            DocumentName = Create<string>(),
            ParameterDescription = null,
            JsonPropertyInfo = null,
            JsonTypeInfo = JsonSerializerOptions.Web.GetTypeInfo(type),
            ApplicationServices = Substitute.For<IServiceProvider>(),
        });

    protected override IOpenApiSchemaTransformer CreateSut() => new UlidSchemaTransformer();
}
