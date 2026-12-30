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
            exception.Path switch
            {
                null or _root => feature.GetPropertiesNamedIn(exception.Message, options).Select(static name => $"'{name}' is missing."),
                var path => [$"'{path.TrimStart('$', '.')}' is not valid."],
            };

        private IEnumerable<string> GetPropertiesNamedIn(string message, JsonSerializerOptions options) =>
            (feature.Endpoint?.Metadata.GetMetadata<IAcceptsMetadata>()?.RequestType).NoneIfNull()
                .AsEnumerable()
                .SelectMany(type => options.GetTypeInfo(type).Properties)
                .Select(static property => property.Name)
                .Where(name => message.Contains($"'{name}'", StringComparison.Ordinal));
    }
}
