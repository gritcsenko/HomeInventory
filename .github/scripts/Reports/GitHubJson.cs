using System.Text.Json.Serialization;

namespace HomeInventory.Scripts.Reports;

/// <summary>Reads responses of the REST API of GitHub.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower, RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(Annotation[]))]
[JsonSerializable(typeof(ArtifactsPage[]))]
[JsonSerializable(typeof(Issue[][]))]
[JsonSerializable(typeof(RepositoryEvent[][]))]
[JsonSerializable(typeof(WorkflowJob[]))]
[JsonSerializable(typeof(WorkflowRunsPage))]
public sealed partial class GitHubJson : JsonSerializerContext;
