using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;

namespace HomeInventory.Web.ErrorHandling;

internal static class InvalidJsonErrors
{
    private const string _root = "$";

    extension(IExceptionHandlerFeature feature)
    {
        public IReadOnlyCollection<Error> GetInvalidJsonErrors(JsonSerializerOptions options) =>
            feature switch
            {
                { Error: BadHttpRequestException { InnerException: JsonException { Path: _root } exception }, Endpoint: { } endpoint } =>
                    [.. endpoint.GetMissingProperties(exception, options).Select(static name => new ValidationError($"'{name}' is missing.", Value: null))],
                { Error: BadHttpRequestException { InnerException: JsonException { Path: { } path and not _root } } } =>
                    [new ValidationError($"'{path.TrimStart('$', '.')}' is not valid.", Value: null)],
                _ => [],
            };
    }

    // JsonException names missing properties only in its message.
    private static IEnumerable<string> GetMissingProperties(this Endpoint endpoint, JsonException exception, JsonSerializerOptions options) =>
        endpoint.Metadata.OfType<IAcceptsMetadata>()
            .Select(static metadata => metadata.RequestType)
            .OfType<Type>()
            .SelectMany(type => options.GetTypeInfo(type).Properties)
            .Select(static property => property.Name)
            .Where(name => exception.Message.Contains($"'{name}'", StringComparison.Ordinal));
}
