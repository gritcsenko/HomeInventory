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
        public Optional<IReadOnlyCollection<Error>> GetInvalidJsonErrors(JsonSerializerOptions options) =>
            ((feature.Error as BadHttpRequestException)?.InnerException as JsonException).NoneIfNull()
                .Select(exception => feature.GetMessages(exception, options).Select<string, Error>(static message => new ValidationError(message, Value: null)).AsReadOnly())
                .Where(static errors => errors.Count > 0);

        private IEnumerable<string> GetMessages(JsonException exception, JsonSerializerOptions options) =>
            exception.Path is _root
                ? feature.Endpoint!.GetPropertiesNamedIn(exception.Message, options).Select(static name => $"'{name}' is missing.")
                : [$"'{exception.Path!.TrimStart('$', '.')}' is not valid."];
    }

    private static IEnumerable<string> GetPropertiesNamedIn(this Endpoint endpoint, string message, JsonSerializerOptions options) =>
        options.GetTypeInfo(endpoint.Metadata.GetRequiredMetadata<IAcceptsMetadata>().RequestType!).Properties
            .Select(static property => property.Name)
            .Where(name => message.Contains($"'{name}'", StringComparison.Ordinal));
}
