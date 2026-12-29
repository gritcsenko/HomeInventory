using System.Text.Json.Serialization;

namespace HomeInventory.Scripts.Reports;

/// <summary>Reads responses of the GraphQL API of GitHub.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(CommitsPage[]))]
public sealed partial class GitHubGraphJson : JsonSerializerContext;
